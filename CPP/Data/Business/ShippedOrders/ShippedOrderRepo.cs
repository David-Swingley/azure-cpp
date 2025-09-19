using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Tracking;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.ShippedOrders
{
    public partial class ShippedOrderRepo : IOrderExternalUpdate
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public ShippedOrderRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<ShippedOrderWithItems> GetByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.ShippedOrders
                .Include(x => x.ShippedOrderItems)
                .Include(x => x.Location)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.ShippedOrderId == id);

            var order = await cQuery
                .Select(o => new ShippedOrderWithItems
                {
                    ShippedOrderId = o.ShippedOrderId,
                    Name = o.Name,
                    Attention = o.Attention,
                    Address1 = o.Address1,
                    Address2 = o.Address2,
                    City = o.City,
                    State = o.State,
                    Zip = o.Zip,
                    ShippingCarrier = o.Location.ShippingCarrier,
                    Items = o.ShippedOrderItems.ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return order;
        }

        public async Task<List<ShippedOrder>> SearchAsync(ShippedOrderRequest request)
        {
            List<ShippedOrder> results = new();

            await using var db = new DB.CPPContext(_options);

            var locQuery = db.ShippedOrders
                .Include(x => x.ShippedOrderConfirmation)
                .Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                locQuery = locQuery.Where(x =>
                    EF.Functions.Like(x.ShipmentName, "%" + request.Query.Replace(" ", "%") + "%"));
            }

            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                if (long.TryParse(request.Location, out long locationId))
                {
                    locQuery = locQuery.Where(x =>
                        EF.Functions.Like(x.Name, "%" + request.Location.Replace(" ", "%") + "%") ||
                        x.LocationId == locationId);
                }
                else
                {
                    locQuery = locQuery.Where(x =>
                        EF.Functions.Like(x.Name, "%" + request.Location.Replace(" ", "%") + "%"));
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Address))
            {
                locQuery = locQuery.Where(x =>
                    EF.Functions.Like(x.Address1, "%" + request.Address.Replace(" ", "%") + "%"));
            }

            if (request.CustomerId > 0)
            {
                locQuery = locQuery.Where(x => x.CustomerId == request.CustomerId);
            }

            if (request.Status > 0)
            {
                locQuery = locQuery.Where(x => x.Status == request.Status);
            }

            locQuery = locQuery.Where(x =>
                x.DateProcessed >= request.StartDate && x.DateProcessed <= request.EndDate.AddDays(1) &&
                x.IsRenewal != true);

            if (request.NoTrackingNumber)
            {
                locQuery = locQuery.Where(x => string.IsNullOrEmpty(x.TrackingNumber));
            }

            var orders = await locQuery
                .AsNoTracking()
                .OrderByDescending(x => x.DateProcessed)
                .Select(c => ShippedOrderMapper.Map(c))
                .ToListAsync();

            results.AddRange(orders);

            return results;
        }

        public async Task<bool> BulkEditFromAdmin(BulkShippedOrderEditRequest request)
        {
            await using DB.CPPContext db = new(_options);

            var originalOrders = await db.ShippedOrders
                .Where(o => request.ShippedOrderIds.Any(id => id == o.ShippedOrderId))
                .ToListAsync();

            foreach (DB.Entities.ShippedOrder originalOrder in originalOrders)
            {
                originalOrder.SpecialInstructions = request.SpecialInstructions;

                db.Update(originalOrder);
            }

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Delete(List<Generic.Item> items)
        {
            await using var db = new DB.CPPContext(_options);

            List<DB.Entities.ShippedOrder> shippedOrders = new();
            List<DB.Entities.ShippedOrderItem> shippedOrderItems = new();

            foreach (var i in items)
            {
                DB.Entities.ShippedOrder so = new()
                {
                    ShippedOrderId = i.Id
                };

                shippedOrders.Add(so);

                var details = await db.ShippedOrderItems
                    .Where(x => x.ShippedOrderId == i.Id)
                    .Select(x => new DB.Entities.ShippedOrderItem
                    {
                        ShippedOrderItemId = x.ShippedOrderItemId
                    })
                    .ToListAsync();

                shippedOrderItems.AddRange(details);
            }

            await using var transaction = await db.Database.BeginTransactionAsync();

            db.RemoveRange(shippedOrderItems);
            await db.SaveChangesAsync();

            db.RemoveRange(shippedOrders);
            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }

        public async Task<List<ShipStationImport>> GetShippedOrdersByIdWithItemsAsync(string orderIds)
        {
            await using var db = new DB.CPPContext(_options);

            List<ShipStationImport> imports = new();

            List<long> ids = orderIds.Split(',').Select(long.Parse).ToList();

            var orders = await db.ShippedOrders
                .Include(x => x.Location)
                .Include(x => x.Customer)
                .Include(x => x.ShippedOrderItems)
                .Where(x => ids.Any(id => id == x.ShippedOrderId) && x.IsRenewal != true)
                .ToListAsync();

            foreach (var order in orders)
            {
                foreach (var item in order.ShippedOrderItems)
                {
                    ShipStationImport ssi = new()
                    {
                        TrackingOrderID = order.ShippedOrderId,
                        ShipReason = "",
                        CustomerID = order.CustomerId,
                        AddressID = order.LocationId,
                        Email = "",
                        Invoice = order.InvoiceNumber,
                        Company = order.Name,
                        Contact = order.Attention,
                        Address1 = order.Address1,
                        Address2 = order.Address2,
                        City = order.City,
                        State = order.State,
                        Zip = order.Zip,
                        Phone = order.Phone,
                        Quantity = item.Quantity,
                        Item = item.Item,
                        Description = item.Description,
                        SpecialInstructions = order.Location.SpecialInstructions,
                        Memo = order.Customer.Memo,
                        TrackingNumber = order.TrackingNumber,
                        ShipDate = order.DateShipped,
                        TrackingStatus = order.TrackingStatus.ToTrackingStatusEnum(),
                        DateDelivered = order.TrackingDeliveryDate,
                        Carrier = order.TrackingCarrier
                    };

                    imports.Add(ssi);
                }
            }

            return imports;
        }

        public async Task<bool> UpdateByTrackingAsync(TrackingDto tracking)
        {
            if (tracking == null)
            {
                return false;
            }

            await using var db = new DB.CPPContext(_options);

            DB.Entities.ShippedOrder order =
                await db.ShippedOrders.FirstOrDefaultAsync(o => o.TrackingId == tracking.Id);
            if (order == null)
            {
                return false;
            }

            if (order.TrackingStatus.ToTrackingStatusEnum() != TrackingStatus.ReshipmentCreated)
            {
                order.TrackingUpdatedAt = tracking.UpdatedAtDate;
                order.TrackingCarrier = tracking.Carrier;
                order.TrackingStatus = tracking.TrackingStatus.ToInt();
                order.TrackingDeliveryDate = tracking.DeliveryDate;

                db.Update(order);

                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> UpdateTrackingNumbersByOrderId(int orderId, string trackingNumber)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ShippedOrder order = await db.ShippedOrders.FirstOrDefaultAsync(o => o.ShippedOrderId == orderId);
            if (order == null)
            {
                return false;
            }

            order.DateShipped = DateTime.Now;
            order.TrackingNumber = trackingNumber;
            order.Status = ShippedOrderStatus.Shipped.ToByte();

            db.Update(order);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateInvoiceNumbersByOrderId(int orderId, string invoiceNumber)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ShippedOrder order = await db.ShippedOrders.Include(x  => x.Location).FirstOrDefaultAsync(o => o.ShippedOrderId == orderId);
            if (order == null)
            {
                return false;
            }

            order.InvoiceNumber = invoiceNumber;
            order.Location.InvoiceNumber = invoiceNumber;

            db.Update(order);
            db.Update(order.Location);

            await db.SaveChangesAsync();

            return true;
        }
        
        public async Task<bool> OrderExists(int orderId)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.ShippedOrders.AnyAsync(o => o.ShippedOrderId == orderId);
        }
    }
}
