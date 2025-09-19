using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Customers;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.Shipments;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.MultiOrder
{
    public partial class MultiOrderRepo : IOrderExternalUpdate
    {
        private readonly DbContextOptions<DB.CPPContext> _options;
        
        private readonly LookupsRepo _lookupsRepo;

        public MultiOrderRepo(DbContextOptions<DB.CPPContext> options, LookupsRepo lookupsRepo)
        {
            _options = options;
            _lookupsRepo = lookupsRepo;
        }

        public async Task<Order> GetByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.MultiOrderOrders
                .Include(x => x.Customer)
                .Include(x => x.MultiOrderLocations)
                    .ThenInclude(x => x.MultiOrderLocationItems.OrderBy(i => i.Item))
                .Where(x => x.OrderId == id)
                .AsNoTracking()
                .AsQueryable();

            var c = await cQuery
                .Select(o => MultiOrderMapper.Map(o))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return c;
        }


        public async Task<List<OrderSearchResponse>> SearchAsync(OrderSearchRequest request)
        {
            await using DB.CPPContext db = new(_options);

            var query = db.MultiOrderOrders
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                if (request.Query.Contains("@"))
                {
                    // search by email
                    query = query.Where(o => EF.Functions.Like(o.Email.ToLower(), "%" + request.Query.Replace(" ", "%") + "%"));
                }
                else if (long.TryParse(request.Query, out _))
                {
                    query = query.Where(o => o.QuoteNumber == request.Query || o.InvoiceNumber == request.Query);
                }
                else
                {
                    query = query.Where(o => EF.Functions.Like(o.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }

            if (request.Status > 0)
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.Type.HasValue)
            {
                query = query.Where(o => o.OrderType == request.Type.Value.ToInt());
            }

            return await query
                .Select(o => new OrderSearchResponse
                {
                    OrderId = o.OrderId,
                    Email = o.Email,
                    Name = o.Name,
                    QuoteNumber = o.QuoteNumber,
                    InvoiceNumber = o.InvoiceNumber,
                    Status = o.Status
                })
                .ToListAsync();
        }

        public async Task<NewOrderWithItems> AddWithItems(NewOrderWithItems order)
        {
            await using var db = new DB.CPPContext(_options);

            var shippingMethods = _lookupsRepo.ShippingMethods();

            DB.Entities.MultiOrderOrder o = new()
            {
                CustomerId = order.CustomerId,
                Name = order.Name,
                Memo = order.Memo,
                Email = order.Email,
                Phone = order.Phone,
                QuoteNumber = order.QuoteNumber,
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Status = MultiOrderStatus.New.ToByte(),
                NetSuiteCustomerId = order.NetSuiteCustomerId,
                SpecialInstructions = order.SpecialInstructions,
                SalesRep = order.SalesRep,
                CustomCode = order.CustomCode,
                PurchaseOrder = order.PurchaseOrder,
                ConsolidatedByLocation = order.ConsolidatedByLocation,
                ConsolidatedByAddressGroup = order.ConsolidatedByAddressGroup,
                ConsolidatedByPurchaseOrder = order.ConsolidatedByPurchaseOrder,
                ManualUpload = order.ManualUpload,
                BillToEmailCC1 = order.BillToEmailCC1,
                BillToEmailCC2 = order.BillToEmailCC2,
                BillToEmailCC3 = order.BillToEmailCC3,
                BillToEmailCC4 = order.BillToEmailCC4,
                BillToEmailCC5 = order.BillToEmailCC5,
                BillingTermId = order.BillingTermId,
                CustomerType = order.CustomerType.GetValueOrDefault(),
                InstallmentFrequency = order.InstallmentFrequency,
                InvoiceFrequency = order.InvoiceFrequency,
                DateToShipLater = order.DateToShipLater
            };

            db.Add(o);

            var i = 1;

            foreach (var vl in order.Locations)
            {
                var l = vl.Data;
                DB.Entities.MultiOrderLocation location = new()
                {
                    Name = l.Name,
                    Attention = l.Attention,
                    Address1 = l.Address1,
                    Address2 = l.Address2,
                    City = l.City,
                    State = l.State,
                    Zip = l.Zip,
                    ShippingCarrier = shippingMethods.FirstOrDefault(x => x.Text == l.ShipMethod)?.Value ?? string.Empty,
                    ShippingCost = l.ShippingCost.GetValueOrDefault(decimal.Zero),
                    AddressBillingGroup = l.AddressGroup,
                    SubId = i,
                    NeedsExport = true
                };

                o.MultiOrderLocations.Add(location);

                #region Add Items

                l.Items
                    .Where(kvp =>
                    {
                        var v = kvp.Value;

                        return !string.IsNullOrWhiteSpace(v.Item) &&
                               !string.IsNullOrWhiteSpace(v.Desc) &&
                               v.Qty > 0;
                    })
                    .Select(kvp =>
                    {
                        var v = kvp.Value;

                        return new DB.Entities.MultiOrderLocationItem
                        {
                            Item = v.Item,
                            Description = v.Desc,
                            Quantity = (short)v.Qty,
                            Price = v.Price
                        };
                    })
                    .ToList()
                    .ForEach(li => location.MultiOrderLocationItems.Add(li));

                #endregion

                i += 1;
            }

            if (order.CustomerId.HasValue)
            {
                DB.Entities.Customer customer = await db.Customers
                    .Where(x => x.CustomerId == order.CustomerId)
                    .FirstOrDefaultAsync();
                if (customer?.SystemOrigin == SystemOrigin.Multi.ToInt())
                {
                    customer.Name = order.Name;
                    customer.Memo = order.Memo;
                    customer.BillToEmail = order.Email;
                    customer.SalesRep = order.SalesRep;
                    customer.CustomCode = order.CustomCode;
                    customer.BlanketPurchaseOrder = order.PurchaseOrder;
                    customer.ConsolidatedByLocation = order.ConsolidatedByLocation;
                    customer.ConsolidatedByAddressGroup = order.ConsolidatedByAddressGroup;
                    customer.ConsolidatedByPurchaseOrder = order.ConsolidatedByPurchaseOrder;
                    customer.ManualUpload = order.ManualUpload;
                    customer.BillToEmailCC1 = order.BillToEmailCC1;
                    customer.BillToEmailCC2 = order.BillToEmailCC2;
                    customer.BillToEmailCC3 = order.BillToEmailCC3;
                    customer.BillToEmailCC4 = order.BillToEmailCC4;
                    customer.BillToEmailCC5 = order.BillToEmailCC5;
                    customer.BillingTermId = order.BillingTermId;
                    customer.CustomerType = order.CustomerType.GetValueOrDefault();
                    customer.InstallmentFrequency = order.InstallmentFrequency;
                    customer.InvoiceFrequency = order.InvoiceFrequency;
                }
            }

            await db.SaveChangesAsync();

            order.OrderId = o.OrderId;
            
            return order;
        }

        public async Task<bool> Update(long id, JsonPatchDocument patch)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.MultiOrderOrder order = await db.MultiOrderOrders
                .Include(o => o.Customer)
                .Where(o => o.OrderId == id)
                .FirstOrDefaultAsync();
            if (order == null)
            {
                return false;
            }

            order.DateModified = DateTime.Now;

            db.Update(order);
            patch.ApplyTo(order);

            DB.Entities.Customer customer = order.Customer;
            if (customer?.SystemOrigin == SystemOrigin.Multi.ToInt())
            {
                customer.Name = order.Name;
                customer.Memo = order.Memo;
                customer.BillToEmail = order.Email;
                customer.SalesRep = order.SalesRep;
                customer.CustomCode = order.CustomCode;
                customer.ConsolidatedByLocation = order.ConsolidatedByLocation;
                customer.ConsolidatedByAddressGroup = order.ConsolidatedByAddressGroup;
                customer.ConsolidatedByPurchaseOrder = order.ConsolidatedByPurchaseOrder;
                customer.ManualUpload = order.ManualUpload;
                customer.BillToEmailCC1 = order.BillToEmailCC1;
                customer.BillToEmailCC2 = order.BillToEmailCC2;
                customer.BillToEmailCC3 = order.BillToEmailCC3;
                customer.BillToEmailCC4 = order.BillToEmailCC4;
                customer.BillToEmailCC5 = order.BillToEmailCC5;
                customer.BillingTermId = order.BillingTermId;
                customer.CustomerType = order.CustomerType;
                customer.InstallmentFrequency = order.InstallmentFrequency;
                customer.InvoiceFrequency = order.InvoiceFrequency;
            }

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckQuoteNumber(string quoteNumber) {

            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                        .Where(x => x.QuoteNumber == quoteNumber)
                                        .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            return true;
        }

        public async Task<bool> CheckInvoiceNumber(long id, string invoiceNumber) {

            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                        .Where(x => x.OrderId != id && x.InvoiceNumber == invoiceNumber)
                                        .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            return true;
        }

        public async Task<bool> SendToProcessing(long id) {
            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                    .Where(x => x.OrderId == id)
                                    .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            order.Status = MultiOrderStatus.ReadyToProcess.ToByte();
            order.DateReadyToProcess = DateTime.Now;

            _db.Update(order);
            _db.SaveChanges();

            return true;

        }


        public async Task<bool> CreateOrder(long id) {
            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                    .Where(x => x.OrderId == id)
                                    .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            order.Status = MultiOrderStatus.Shipped.ToByte();
            order.DateReadyToShip = DateTime.Now;

            _db.Update(order);
            _db.SaveChanges();

            return true;
        }

        public async Task<bool> Revert(long id) {
            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                    .Where(x => x.OrderId == id)
                                    .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            order.Status = 1;
            order.DateReadyToProcess = null;

            _db.Update(order);
            _db.SaveChanges();

            return true;

        }

        public async Task<ShippedOrderWithItems> GetShippedByIdAsync(long locationId)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.MultiOrderLocations
                .AsNoTracking()
                .Include(l => l.MultiOrderOrder)
                .Include(l => l.MultiOrderLocationItems)
                .Where(l => l.LocationId == locationId)
                .Select(l => ShippedOrderMapper.Map(l))
                .FirstOrDefaultAsync();
        }

        public async Task<List<ShippedOrder>> SearchShippedAsync(ShippedOrderSearchRequest request) {
            var results = new List<ShippedOrder>();

            using var _db = new DB.CPPContext(_options);

            var locQuery = _db.MultiOrderLocations
                                .Include(x => x.MultiOrderOrder)
                                .AsQueryable();

            locQuery = locQuery.Where(x => x.MultiOrderOrder.Status == MultiOrderStatus.Shipped.ToByte());

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                if (request.Query.Contains("@")) {  //search by email
                    locQuery = locQuery.Where(x => EF.Functions.Like(x.MultiOrderOrder.Email.ToLower(), "%" + request.Query.Replace(" ", "%") + "%"));
                }
                else if (long.TryParse(request.Query, out long num)) {
                    locQuery = locQuery.Where(x => x.MultiOrderOrder.InvoiceNumber == request.Query);
                }
                else {
                    locQuery = locQuery.Where(x => EF.Functions.Like(x.MultiOrderOrder.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }
            else {
                if(request.SearchType == "0") {
                    locQuery = locQuery.Where(x => x.MultiOrderOrder.DateReadyToShip >= request.StartDate && x.MultiOrderOrder.DateReadyToShip <= request.EndDate.AddDays(1));
                }
                else {
                    locQuery = locQuery.Where(x => x.DateShipped >= request.StartDate && x.DateShipped <= request.EndDate);

                }
            }

            locQuery = locQuery.OrderByDescending(x => x.MultiOrderOrder.DateReadyToShip);

            var orders = await locQuery
                                    .Select(c => ShippedOrderMapper.Map(c))
                                    .AsNoTracking()
                                    .ToListAsync();

            results.AddRange(orders);

            return results;
        }


        public async Task<List<ShippedOrder>> GetShippedOrdersByLocationIdsAsync(string locationIds) {
            using var _db = new DB.CPPContext(_options);

            List<ShippedOrder> shipped = new List<ShippedOrder>();

            List<long> ids = locationIds.Split(',').Select(long.Parse).ToList();

            var orders = await _db.MultiOrderLocations
                                    .Include(x => x.MultiOrderOrder)
                                    .Where(x => ids.Any(id => id == x.LocationId))
                                    .AsNoTracking()
                                    .ToListAsync();


            foreach (var loc in orders) {
                ShippedOrder so = ShippedOrderMapper.Map(loc);

                shipped.Add(so);
            };

            return shipped;
        }


        public async Task<bool> AddLocation(long id, NewLocation location)
        {
            await using var db = new DB.CPPContext(_options);

            var order = await db.MultiOrderOrders
                .Where(x => x.OrderId == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (order == null)
            {
                return false;
            }

            var nextSubId = await db.MultiOrderLocations
                .Where(x => x.OrderId == id)
                .OrderByDescending(x => x.SubId)
                .Select(x => x.SubId)
                .FirstOrDefaultAsync() ?? 1;

            DB.Entities.MultiOrderLocation loc = new()
            {
                Name = location.Name,
                Attention = location.Attention,
                Address1 = location.Address1,
                Address2 = location.Address2,
                City = location.City,
                State = location.State,
                Zip = location.Zip,
                ShippingCarrier = location.ShippingCarrier,
                ShippingCost = location.ShippingCost,
                AddressBillingGroup = location.AddressBillingGroup,
                SubId = nextSubId,
                OrderId = order.OrderId,
                NeedsExport = true
            };

            db.Add(loc);

            await db.SaveChangesAsync();

            return true;
        }





        public async Task<bool> UpdateLocations(List<PatchList> items) {

            using var _db = new DB.CPPContext(_options);


            foreach (var item in items) {
                var location = await _db.MultiOrderLocations
                                            .Include(x => x.MultiOrderLocationItems)
                                            .Where(x => x.LocationId == item.Id)
                                            .FirstOrDefaultAsync();

                if (location == null) {
                    return false;
                }

                _db.Update(location);
                item.Patch.ApplyTo(location);

                await _db.SaveChangesAsync();
            }

            return true;
        }


        public async Task<bool> Delete(long id) {

            using var _db = new DB.CPPContext(_options);

            var order = await _db.MultiOrderOrders
                                    .Include(x => x.MultiOrderLocations)
                                        .ThenInclude(x => x.MultiOrderLocationItems)
                                    .Where(x => x.OrderId == id)
                                    .FirstOrDefaultAsync();

            if (order == null) {
                return false;
            }

            _db.Remove(order);
            _db.SaveChanges();

            return true;
        }

        public async Task<bool> DeleteLocations(List<long> locationsIds) {
            using var _db = new DB.CPPContext(_options);

            foreach(var id in locationsIds) {
                var order = await _db.MultiOrderLocations
                                        .Include(x => x.MultiOrderLocationItems)
                                        .Where(x => x.LocationId == id)
                                        .FirstOrDefaultAsync();

                if (order != null) {
                    _db.Remove(order);
                }
            }

            _db.SaveChanges();

            return true;
        }

        public async Task<List<PrintCountItem>> GetPrintCountsByIdAsync(long orderId) {
            using var _db = new DB.CPPContext(_options);

            List<PrintCountItem> results = new List<PrintCountItem>();

            var order = await _db.MultiOrderOrders
                                    .Include(x => x.MultiOrderLocations)
                                        .ThenInclude(x => x.MultiOrderLocationItems)
                                    .Where(x => x.OrderId == orderId)
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync();

            if (order != null) {
                foreach (var loc in order.MultiOrderLocations) {
                    foreach (var item in loc.MultiOrderLocationItems) {
                        PrintCountItem pci = new PrintCountItem {
                            Item = item.Item,
                            Description = item.Description,
                            Quantity = item.Quantity
                        };

                        var exists = results.Where(x => x.Item == pci.Item && x.Description == pci.Description).FirstOrDefault();

                        if (exists != null) {
                            exists.Quantity += pci.Quantity;
                        }
                        else {
                            results.Add(pci);
                        }
                    }
                }

                results = results.OrderBy(x => x.Item).ThenBy(x => x.Description).ToList();
            }

            return results;
        }

        public async Task<bool> UpdateTrackingNumbersByOrderId(int orderId, string trackingNumber)
        {
            using var _db = new DB.CPPContext(_options);

            var locations = await _db.MultiOrderLocations
                                    .Where(x => x.LocationId == orderId)
                                    .ToListAsync();

            foreach (var loc in locations)
            {
                loc.DateShipped = DateTime.Now;
                loc.TrackingNumber = trackingNumber;
                
                _db.Update(loc);
            }

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateInvoiceNumbersByOrderId(int orderId, string invoiceNumber)
        {
            using var _db = new DB.CPPContext(_options);

            var locations = await _db.MultiOrderLocations
                                    .Include(x => x.MultiOrderOrder)
                                    .Where(x => x.LocationId == orderId)
                                    .ToListAsync();

            
            foreach (var location in locations)
            {
                location.MultiOrderOrder.InvoiceNumber = invoiceNumber;
                _db.Update(location.MultiOrderOrder);
            }

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> OrderExists(int orderId)
        {
            using var _db = new DB.CPPContext(_options);

            return await _db.MultiOrderLocations
                .AnyAsync(x => x.LocationId == orderId);
        }
    }
}
