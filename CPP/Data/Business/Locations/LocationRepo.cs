using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using CPP.Data.Business.Cache;
using CPP.Data.Business.FulfillmentOrders;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Logs;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.Replacements;
using CPP.Data.Business.Reshipments;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CPP.Data.Business.UpdateOrders;
using CPP.Data.Business.Uploads;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CPP.Data.Business.Locations
{
    public class LocationRepo
    {
        private const string TelecommuteItemsSeparator = ",";

        private readonly DbContextOptions<DB.CPPContext> _options;

        private readonly Regex _cpp = new(@"\dCPP\w\w", RegexOptions.Compiled);
        private readonly Regex _cppsp = new(@"\dCPP\w\wSP", RegexOptions.Compiled);

        private Dictionary<long, bool> _initialOrders = new();
        
        private readonly LookupsRepo _lookupsRepo;

        public LocationRepo(DbContextOptions<DB.CPPContext> options, LookupsRepo lookupsRepo)
        {
            _options = options;
            _lookupsRepo = lookupsRepo;
        }

        public async Task<Location> GetByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Locations
                .Include(l => l.Customer)
                    .ThenInclude(c => c.AddressGroups)
                .Include(l => l.Customer)
                    .ThenInclude(c => c.Pricings)
                .Include(l => l.LocationItems)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.LocationId == id);

            var l = await cQuery
                .Select(l => LocationMapper.Map(l))
                .FirstOrDefaultAsync();
            if (l == null)
            {
                return null;
            }

            var checkForReplacement = await db.ReplacementOrders
                .Include(x => x.Customer)
                .Where(x => x.LocationId == l.LocationId && x.RequestDate >= DateTime.Now.AddDays(-60))
                .FirstOrDefaultAsync();
            if (checkForReplacement != null &&
                checkForReplacement.Customer.RequireReplacementApproval == true)
            {
                l.ReplacementWithin60Days = true;
            }

            var checkForRecentShipment = await db.ShippedOrders
                .Where(x => x.LocationId == l.LocationId &&
                            x.DateProcessed >= DateTime.Now.AddDays(-60) &&
                            x.ShipmentName != "Initial Poster Shipment" &&
                            x.IsRenewal != true)
                .FirstOrDefaultAsync();
            if (checkForRecentShipment != null)
            {
                l.RecentOrUpcomingShipment = true;
            }
            else
            {
                var checkForUpcomingShipment = await db.ShipmentQueues
                    .Where(x => x.LocationId == l.LocationId)
                    .FirstOrDefaultAsync();
                if (checkForUpcomingShipment != null)
                {
                    l.RecentOrUpcomingShipment = true;
                }
            }

            return l;
        }



        public async Task<List<Location>> SearchAsync(LocationSearchRequest request) {
            var results = new List<Location>();

            using var _db = new DB.CPPContext(_options);

            var locQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Query)) {

                if (request.Query.Length >= 6 && request.Query.Length <= 8 && Int32.TryParse(request.Query, out _)) { //invoice # search
                    locQuery = locQuery.Where(x => x.InvoiceNumber == request.Query);
                }
                else {
                    locQuery = locQuery.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));

                }

                if (request.Status < 10) {
                    locQuery = locQuery.Where(x => x.Status == request.Status);
                }

                var locations = await locQuery
                                        .Select(l => LocationMapper.Map(l))
                                        .AsNoTracking()
                                        .ToListAsync();

                results.AddRange(locations);
            }

            return results;
        }

        public async Task<List<Location>> GetNewOrdersAsync(SearchRequest request = null) {
            var results = new List<Location>();

            using var _db = new DB.CPPContext(_options);

            var locQuery = _db.Locations
                                .Include(x => x.LocationItems)
                                .Include(x => x.LocationInitialAddresses)
                                .Include(x => x.Customer)
                                    .ThenInclude(x => x.AddressGroups)
                                .Include(x => x.Customer)
                                    .ThenInclude(x => x.CustomerLogins)
                                .Include(x => x.Customer)
                                    .ThenInclude(x => x.Pricings)
                                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                                .AsQueryable();

            locQuery = locQuery.Where(x => x.Status == 1);

            if (request != null) {
                if (request.StartDate.HasValue) {
                    locQuery = locQuery.Where(x => x.DateToShip >= request.StartDate);
                }

                if (request.EndDate.HasValue) {
                    var endDate = request.EndDate.Value.AddDays(1);

                    locQuery = locQuery.Where(x => x.DateToShip < endDate);
                }
                
                if (request.Query.Contains("@")) {  //search by email
                    locQuery = locQuery.Where(x => x.Customer.CustomerLogins.Any(x => x.Email.ToLower() == request.Query.ToLower()));
                }
                else if (long.TryParse(request.Query, out _)) {
                    locQuery = locQuery.Where(x => x.InvoiceNumber == request.Query && x.InvoiceNumber != null);
                }
                else {
                    locQuery = locQuery.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }

                if (request.Filter == "2") {
                    locQuery = locQuery.Where(x => x.IsOnHold == null || x.IsOnHold == false);
                }
            }

            var locations = await locQuery.AsNoTracking().ToListAsync();

            foreach (var l in locations) {
                var loc = LocationMapper.Map(l);

                if ((bool)l.HasInitialAddress) {
                    var ia = l.LocationInitialAddresses.FirstOrDefault();
                    loc.Name = ia.Name;
                    loc.Attention = ia.Attention;
                    loc.Address1 = ia.Address1;
                    loc.Address2 = ia.Address2;
                    loc.City = ia.City;
                    loc.State = ia.State;
                    loc.Zip = ia.Zip;
                }

                results.Add(loc);
            }

            results = results.OrderBy(x => x.DateToShip).ToList();

            return results;
        }

        public async Task<List<ReplacementOrder>> SearchReplacementOrdersAsync(
            SearchRequest request = null,
            string orderIds = null)
        {
            var results = new List<ReplacementOrder>();

            await using var db = new DB.CPPContext(_options);

            var query = db.ReplacementOrders
                .Include(x => x.ReplacementOrderItems)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.AddressGroups)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.CustomerLogins)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .Include(x => x.Location)
                .Include(x => x.AddressGroup)
                .AsQueryable();

            query = query.Where(x => x.IsShipped == false);

            if (request != null)
            {
                if (request.Query.Contains("@"))
                {
                    //search by email
                    query = query.Where(x => x.Customer.CustomerLogins.Any(x => x.Email.ToLower() == request.Query.ToLower()));
                }
                else if (int.TryParse(request.Query, out _))
                {
                    query = query.Where(x => x.InvoiceNumber == request.Query);
                }
                else
                {
                    query = query.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }

            if (!string.IsNullOrWhiteSpace(orderIds))
            {
                List<long> ids = new();

                foreach (string s in orderIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (long.TryParse(s, out long id))
                    {
                        ids.Add(id);
                    }
                }

                if (ids.Count > 0)
                {
                    query = query.Where(x => ids.Any(id => id == x.ReplacementOrderId));
                }
            }

            var locations = await query
                .Select(c => ReplacementMapper.Map(c))
                .AsNoTracking()
                .ToListAsync();
            foreach (var x in locations)
            {
                x.Items = x.InternalItems
                    .Select(y => Items.FulfillmentItemMapper.Map(y, x.Customer))
                    .ToList();
            }

            results.AddRange(locations);

            return results;
        }


        public async Task<List<UpdateOrder>> SearchUpdateOrdersAsync(SearchRequest request = null)
        {
            var results = new List<UpdateOrder>();

            await using var db = new DB.CPPContext(_options);

            var query = db.UpdateOrders
                .Include(x => x.UpdateOrderItems)
                .Include(x => x.Location)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.AddressGroups)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.CustomerLogins)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .AsQueryable();

            query = query.Where(x => x.IsShipped == false);

            if (request != null)
            {
                if (request.Query.Contains("@"))
                {
                    query = query.Where(x => x.Customer.CustomerLogins.Any(x => x.Email.ToLower() == request.Query.ToLower()));
                }
                else if (int.TryParse(request.Query, out _))
                {
                    query = query.Where(x => x.InvoiceNumber == request.Query);
                }
                else
                {
                    query = query.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }

            var locations = await query
                .Select(c => UpdateOrderMapper.Map(c))
                .AsNoTracking()
                .ToListAsync();

            foreach (var x in locations)
            {
                x.Items = x.InternalItems
                    .Select(y => Items.FulfillmentItemMapper.Map(y, x.Customer))
                    .ToList();
            }

            results.AddRange(locations);

            return results;
        }

        public async Task<bool> DeleteUpdateOrderFromFulfillment(List<Item> items)
        {
            await using var db = new DB.CPPContext(_options);

            var orders = items
                .Select(item => new DB.Entities.UpdateOrder
                {
                    UpdateOrderId = item.Id,
                })
                .ToList();

            db.RemoveRange(orders);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CreateUpdateOrderFromFulfillment(List<Item> items)
        {
            await using var db = new DB.CPPContext(_options);

            foreach (var item in items)
            {
                DB.Entities.UpdateOrder updateOrder = await db.UpdateOrders
                    .Include(x => x.UpdateOrderItems)
                    .Where(x => x.UpdateOrderId == item.Id)
                    .FirstOrDefaultAsync();
                if (updateOrder != null)
                {
                    DB.Entities.ShippedOrder shippedOrder = new()
                    {
                        LocationId = updateOrder.LocationId,
                        CustomerId = updateOrder.CustomerId,
                        InvoiceNumber = updateOrder.InvoiceNumber,
                        Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                        Name = updateOrder.Name,
                        Attention = updateOrder.Attention,
                        Address1 = updateOrder.Address1,
                        Address2 = updateOrder.Address2,
                        City = updateOrder.City,
                        State = updateOrder.State,
                        Zip = updateOrder.Zip,
                        ShippingCarrier = updateOrder.ShippingCarrier,
                        Phone = updateOrder.Phone,
                        SpecialInstructions = updateOrder.SpecialInstructions,
                        DateProcessed = DateTime.Now,
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        ShipmentName = "Quantity Update Order",
                        NeedsExport = true,
                        OrderType = ShippedOrderType.QuantityUpdate.ToInt(),
                        ShippingCost = updateOrder.ShippingCost,
                        CustomCode = updateOrder.CustomCode,
                        AddressGroupId = updateOrder.AddressGroupId,
                        PurchaseOrder = updateOrder.PurchaseOrder
                    };
                    
                    var shippedOrderItems = updateOrder.UpdateOrderItems
                        .Select(li => new DB.Entities.ShippedOrderItem
                        {
                            ShippedOrder = shippedOrder,
                            Item = li.Item,
                            Quantity = Convert.ToInt16(li.Quantity),
                            Description = li.Description
                        })
                        .ToList();

                    await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                    db.ShippedOrders.Add(shippedOrder);
                    db.ShippedOrderItems.AddRange(shippedOrderItems);

                    updateOrder.IsShipped = true;
                    updateOrder.ShippedDate = DateTime.Now;
                    db.Update(updateOrder);

                    await db.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
            }

            return true;
        }

        public async Task<bool> UpdateUpdateOrderFromFulfillment(List<PatchList> items)
        {
            await using var db = new DB.CPPContext(_options);

            List<DB.Entities.UpdateOrder> updates = new();

            foreach (var item in items)
            {
                var updateOrder =
                    await db.UpdateOrders.Where(x => x.UpdateOrderId == item.Id).FirstOrDefaultAsync();
                if (updateOrder == null)
                {
                    continue;
                }

                item.Patch.ApplyTo(updateOrder);

                updates.Add(updateOrder);
            }

            await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

            db.UpdateRange(updates);

            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }

        public async Task<List<Location>> SearchBulkEditAsync(LocationSearchRequest request)
        {
            var results = new List<Location>();

            long customerId = 0;

            await using var db = new DB.CPPContext(_options);

            if (request.CustomerId != null)
            {
                var cQuery = await db.Customers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId);
                if (cQuery != null)
                {
                    customerId = cQuery.CustomerId;
                }
                else
                {
                    return results;
                }
            }
            else if (!string.IsNullOrWhiteSpace(request.Query))
            {
                var logQuery = await db.CustomerLogins
                    .AsNoTracking()
                    .Include(x => x.Customer)
                    .Where(x => x.Customer.Active == true && EF.Functions.Like(x.Email.ToLower(), "%" + request.Query.ToLower().Replace(" ", "%") + "%"))
                    .FirstOrDefaultAsync();
                if (logQuery != null)
                {
                    customerId = logQuery.CustomerId;
                }
                else
                {
                    return results;
                }
            }

            var locQuery = db.Locations.Where(x => x.LocationType == LocationType.Physical.ToInt()).AsQueryable();

            if (request.Status < 10)
            {
                locQuery = locQuery.Where(x => x.Status == request.Status);
            }

            if (request.ExpireDateStart != null)
            {
                locQuery = locQuery.Where(x => x.EndDate >= request.ExpireDateStart);
            }

            if (request.ExpireDateEnd != null)
            {
                locQuery = locQuery.Where(x => x.EndDate <= request.ExpireDateEnd);
            }

            if (!string.IsNullOrEmpty(request.City))
            {
                locQuery = locQuery.Where(x => EF.Functions.Like(x.City.ToLower(), request.City.ToLower().Replace(" ", "%") + "%"));
            }

            if (!string.IsNullOrEmpty(request.State))
            {
                locQuery = locQuery.Where(x => x.State.ToLower() == request.State.ToLower());
            }

            if (!string.IsNullOrEmpty(request.Zip))
            {
                locQuery = locQuery.Where(x => EF.Functions.Like(x.Zip.ToLower(), request.Zip.ToLower().Replace(" ", "%") + "%"));
            }

            if (!string.IsNullOrWhiteSpace(request.CustomCode))
            {
                locQuery = locQuery
                    .Include(x => x.Customer)
                    .Where(x => x.CustomCode == request.CustomCode || x.Customer.CustomCode == request.CustomCode);
            }

            if (customerId != 0)
            {
                locQuery = locQuery.Where(x => x.CustomerId == customerId);
            }

            if (request.BadAddress)
            {
                locQuery = locQuery.Where(x => x.IsBadAddress == true);
            }

            if (request.RenewalRequested)
            {
                locQuery = locQuery.Where(x => x.IsRenewalRequested == true);
            }

            if (request.OnHold)
            {
                locQuery = locQuery.Where(x => x.IsOnHold == true);
            }

            if (request.ItemId != null)
            {
                locQuery = locQuery.Include(x => x.LocationItems);

                var code = await db.Items
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ItemId == request.ItemId && x.Active == true);
                if (code != null)
                {
                    locQuery = locQuery.Where(x => x.LocationItems.Any(y => y.Item == code.Name));
                }
            }

            var locations = await locQuery
                .Select(l => LocationMapper.Map(l))
                .AsNoTracking()
                .ToListAsync();

            results.AddRange(locations);

            results = results.OrderBy(x => x.EndDate).ToList();

            return results;
        }


        public async Task<bool> RenewLocationsAsync(LocationRenewalRequest request) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var l in request.Locations) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.InvoiceNumber = request.Invoice;
                    location.EndDate = request.RenewalDate;
                    location.IsRenewalRequested = false;

                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetShippingAsync(LocationSetShippingRequest request) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var l in request.Locations) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.ShippingCarrier = request.ShippingCarrier;

                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> SetShipDateAsync(LocationSetShipDateRequest request) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var l in request.Locations) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.DateToShip = request.ShipDate;

                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> InactivateLocationsAsync(List<Data.Business.Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();
            List<DB.Entities.ShipmentQueue> queues = new List<DB.Entities.ShipmentQueue>();

            foreach (var l in items) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    var sq = await _db.ShipmentQueues.Where(x => x.LocationId == l.Id).ToListAsync();

                    if (sq != null && sq.Count > 0) {
                        queues.AddRange(sq);
                    }

                    location.Status = 0;
                    location.IsBadAddress = false;
                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            _db.RemoveRange(queues);

            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> SetOnHoldLocationsAsync(List<Data.Business.Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            var locations = new List<DB.Entities.Location>();

            foreach (var l in items) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.IsOnHold = false;
                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);

            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DoNotRenewLocationsAsync(List<Data.Business.Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var l in items) {
                var location = await _db.Locations.Where(x => x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.Status = 3;

                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> QuickReplaceLocationsAsync(List<Data.Business.Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var l in items) {
                var location = await _db.Locations
                    .Include(x => x.LocationItems)
                    .Where(x => x.LocationId == l.Id)
                    .FirstOrDefaultAsync();

                if (location != null) {
                    DB.Entities.ReplacementOrder replacement = new() {
                        LocationId = location.LocationId,
                        CustomerId = location.CustomerId,
                        RequestDate = DateTime.Now,
                        InvoiceNumber = string.Empty,
                        Name = location.Name,
                        Attention = location.Attention,
                        Address1 = location.Address1,
                        Address2 = location.Address2,
                        City = location.City,
                        State = location.State,
                        Zip = location.Zip,
                        ShippingCarrier = location.ShippingCarrier,
                        Phone = location.Phone,
                        SpecialInstructions = location.SpecialInstructions,
                        IsShipped = false,
                        DoNotBill = true,
                        CustomCode = location.CustomCode,
                        PurchaseOrder = location.PurchaseOrder,
                        ShippingCost = location.ShippingCost
                    };

                    using (var transaction = await _db.Database.BeginTransactionAsync()) {
                        try {
                            _db.Add(replacement);
                            await _db.SaveChangesAsync();


                            List<DB.Entities.ReplacementOrderItem> newItems = new List<DB.Entities.ReplacementOrderItem>();
                            foreach (var item in location.LocationItems) {

                                DB.Entities.ReplacementOrderItem roi = new DB.Entities.ReplacementOrderItem {
                                    ReplacementOrderId = replacement.ReplacementOrderId,
                                    Item = item.Item,
                                    Description = item.Description,
                                    Quantity = item.Quantity
                                };
                                newItems.Add(roi);
                            }

                            _db.AddRange(newItems);
                            await _db.SaveChangesAsync();

                            transaction.Commit();
                        }
                        catch {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }

            return true;
        }


        public async Task<bool> ApplyAutoItems(long autoItemId) {
            using var _db = new DB.CPPContext(_options);

            var autoItem = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.AutoItemZips).Where(x => x.AutoItemId == autoItemId).FirstOrDefault();

            if (autoItem.CustomerId != null) { // need to match this customer

                if (string.IsNullOrWhiteSpace(autoItem.State) && autoItem.AutoItemZips.Count == 0) {
                    using var _db2 = new DB.CPPContext(_options);
                    var locations = await _db2.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == autoItem.CustomerId && x.Status == 2 && x.Customer.UseAutoAddons == true).ToListAsync();

                    foreach (var loc in locations) {

                        short qtyToUse = 0;
                        //find a cpp item for quantity
                        //var cppItems = loc.LocationItems.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                        var cppItems = loc.LocationItems.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();
                        if (cppItems.Count > 0) {
                            foreach (var i in cppItems) {
                                if (i.Quantity > qtyToUse) {
                                    qtyToUse = i.Quantity;
                                }
                            }
                        }

                        if (qtyToUse > 0) {
                            using var _db3 = new DB.CPPContext(_options);

                            List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                            foreach (var item in autoItem.AutoItemMappings) {
                                DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                    LocationId = loc.LocationId,
                                    Item = item.Item.Name,
                                    Description = item.Item.Description,
                                    Quantity = qtyToUse
                                };

                                var exists = loc.LocationItems.Where(x => x.Item == li.Item).FirstOrDefault();
                                if (exists == null) {
                                    items.Add(li);
                                }
                            }

                            if (items.Count > 0) {
                                _db3.AddRange(items);
                                await _db3.SaveChangesAsync();
                            }
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(autoItem.State)) { // need to match this state

                    using var _db5 = new DB.CPPContext(_options);
                    var locations3 = await _db5.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == autoItem.CustomerId && x.State.ToUpper() == autoItem.State.ToUpper() && x.Status == 2 && x.Customer.UseAutoAddons == true).ToListAsync();

                    foreach (var loc in locations3) {

                        short qtyToUse = 0;
                        //find a cpp item for quantity
                        //var cppItems = loc.LocationItems.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                        var cppItems = loc.LocationItems.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                        if (cppItems.Count > 0) {
                            foreach (var i in cppItems) {
                                if (i.Quantity > qtyToUse) {
                                    qtyToUse = i.Quantity;
                                }
                            }
                        }

                        if (qtyToUse > 0) {
                            using var _db3 = new DB.CPPContext(_options);

                            List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                            foreach (var item in autoItem.AutoItemMappings) {
                                DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                    LocationId = loc.LocationId,
                                    Item = item.Item.Name,
                                    Description = item.Item.Description,
                                    Quantity = qtyToUse
                                };

                                var exists = loc.LocationItems.Where(x => x.Item == li.Item).FirstOrDefault();
                                if (exists == null) {
                                    items.Add(li);
                                }
                            }

                            if (items.Count > 0) {
                                _db3.AddRange(items);
                                await _db3.SaveChangesAsync();
                            }
                        }
                    }
                }




                if (autoItem.AutoItemZips.Count > 0) {
                    var zips = autoItem.AutoItemZips.Select(x => x.Zip).ToArray();

                    using var _db4 = new DB.CPPContext(_options);
                    var locations2 = await _db4.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == autoItem.CustomerId && zips.Contains(x.Zip) && x.Status == 2 && x.Customer.UseAutoAddons == true).ToListAsync();

                    foreach (var loc in locations2) {

                        short qtyToUse = 0;
                        //find a cpp item for quantity
                        //var cppItems = loc.LocationItems.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                        var cppItems = loc.LocationItems.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                        if (cppItems.Count > 0) {
                            foreach (var i in cppItems) {
                                if (i.Quantity > qtyToUse) {
                                    qtyToUse = i.Quantity;
                                }
                            }
                        }

                        if (qtyToUse > 0) {
                            using var _db3 = new DB.CPPContext(_options);

                            List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                            foreach (var item in autoItem.AutoItemMappings) {
                                DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                    LocationId = loc.LocationId,
                                    Item = item.Item.Name,
                                    Description = item.Item.Description,
                                    Quantity = qtyToUse
                                };

                                var exists = loc.LocationItems.Where(x => x.Item == li.Item).FirstOrDefault();
                                if (exists == null) {
                                    items.Add(li);
                                }
                            }

                            if (items.Count > 0) {
                                _db3.AddRange(items);
                                await _db3.SaveChangesAsync();
                            }
                        }
                    }
                }

            }


            //duplicate code if no customer selected
            if (!string.IsNullOrWhiteSpace(autoItem.State) && autoItem.CustomerId == null) { // need to match this state

                using var _db2 = new DB.CPPContext(_options);
                var locations = await _db2.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && x.State.ToUpper() == autoItem.State.ToUpper() && x.Status == 2 && x.Customer.UseAutoAddons == true).ToListAsync();

                foreach (var loc in locations) {

                    short qtyToUse = 0;
                    //find a cpp item for quantity
                    //var cppItems = loc.LocationItems.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                    var cppItems = loc.LocationItems.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                    if (cppItems.Count > 0) {
                        foreach (var i in cppItems) {
                            if (i.Quantity > qtyToUse) {
                                qtyToUse = i.Quantity;
                            }
                        }
                    }

                    if (qtyToUse > 0) {
                        using var _db3 = new DB.CPPContext(_options);

                        List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                        foreach (var item in autoItem.AutoItemMappings) {
                            DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                LocationId = loc.LocationId,
                                Item = item.Item.Name,
                                Description = item.Item.Description,
                                Quantity = qtyToUse
                            };

                            var exists = loc.LocationItems.Where(x => x.Item == li.Item).FirstOrDefault();
                            if (exists == null) {
                                items.Add(li);
                            }
                        }

                        if (items.Count > 0) {
                            _db3.AddRange(items);
                            await _db3.SaveChangesAsync();
                        }
                    }
                }
            }


            //duplicate code if no customer selected
            if (autoItem.AutoItemZips.Count > 0 && autoItem.CustomerId == null) {
                var zips = autoItem.AutoItemZips.Select(x => x.Zip).ToArray();

                using var _db2 = new DB.CPPContext(_options);
                var locations = await _db2.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && zips.Contains(x.Zip) && x.Status == 2 && x.Customer.UseAutoAddons == true).ToListAsync();

                foreach (var loc in locations) {

                    short qtyToUse = 0;
                    //find a cpp item for quantity
                    //var cppItems = loc.LocationItems.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                    var cppItems = loc.LocationItems.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                    if (cppItems.Count > 0) {
                        foreach (var i in cppItems) {
                            if (i.Quantity > qtyToUse) {
                                qtyToUse = i.Quantity;
                            }
                        }
                    }

                    if (qtyToUse > 0) {
                        using var _db3 = new DB.CPPContext(_options);

                        List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                        foreach (var item in autoItem.AutoItemMappings) {
                            DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                LocationId = loc.LocationId,
                                Item = item.Item.Name,
                                Description = item.Item.Description,
                                Quantity = qtyToUse
                            };

                            var exists = loc.LocationItems.Where(x => x.Item == li.Item).FirstOrDefault();
                            if (exists == null) {
                                items.Add(li);
                            }
                        }

                        if (items.Count > 0) {
                            _db3.AddRange(items);
                            await _db3.SaveChangesAsync();
                        }
                    }
                }
            }

            return true;
        }



        public async Task<Location> Add(Location location) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.Location l = new() {
                CustomerId = location.CustomerId,
                Name = location.Name,
                Attention = location.Attention,
                Address1 = location.Address1,
                Address2 = location.Address2,
                City = location.City,
                State = location.State,
                Zip = location.Zip,
                Phone = location.Phone,
                Status = location.Status,
                StartDate = location.StartDate,
                EndDate = location.EndDate,
                DateToShip = location.DateToShip ?? DateTime.Now,
                InvoiceNumber = location.InvoiceNumber,
                ShippingCarrier = location.ShippingCarrier,
                PlanYear = location.PlanYear,
                SpecialInstructions = location.SpecialInstructions,
                CustomCode = location.CustomCode,
                PurchaseOrder = location.PurchaseOrder,
                ShippingCost = location.ShippingCost,
                HasInitialAddress = location.HasInitialAddress,
                IsBadAddress = false,
                IsRenewalRequested = false,
                IsOnHold = false,
                DateCreated = DateTime.Now,
                DateModifed = DateTime.Now,
                NeedsExport = true,
                IsRenewal = false,
                AddressGroupId = location.AddressGroupId,
                QRCodeEmail = location.QRCodeEmail,
                BillToEmail = location.BillToEmail,
                BillToEmailCC1 = location.BillToEmailCC1,
                BillToEmailCC2 = location.BillToEmailCC2,
                BillToEmailCC3 = location.BillToEmailCC3,
                BillToEmailCC4 = location.BillToEmailCC4,
                BillToEmailCC5 = location.BillToEmailCC5,
            };

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.Add(l);
                    await _db.SaveChangesAsync();

                    if (location.HasInitialAddress) {

                        DB.Entities.LocationInitialAddress initialAddress = new() {
                            LocationId = l.LocationId,
                            Name = location.NameExtra,
                            Attention = location.AttentionExtra,
                            Address1 = location.Address1Extra,
                            Address2 = location.Address2Extra,
                            City = location.CityExtra,
                            State = location.StateExtra,
                            Zip = location.ZipExtra,
                        };

                        _db.Add(initialAddress);
                        await _db.SaveChangesAsync();
                    }

                    List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();
                    foreach (var item in location.Items) {
                        DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                            LocationId = l.LocationId,
                            //ItemId = item.ItemId,
                            Item = item.Item,
                            Description = item.Description,
                            Quantity = (short)item.Quantity,
                        };
                        items.Add(li);
                    }



                    short qtyToUse = 0;

                    var customer = _db.Customers.Where(x => x.CustomerId == l.CustomerId).FirstOrDefault();
                    var planYear = location.PlanYear;
                    var useAutoItems = (bool)customer.UseAutoAddons;

                    var cppItems = items.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                    if (cppItems.Count > 0) {
                        foreach (var i in cppItems) {
                            i.Item = planYear.ToString() + i.Item.Substring(1);
                            i.Description = planYear.ToString() + i.Description.Substring(1);

                            if (i.Quantity > qtyToUse) {
                                qtyToUse = i.Quantity;
                            }
                        }
                    }

                    if (qtyToUse > 0 && useAutoItems) {
                        //var tempZip = l.Zip.Take(5).ToString();
                        var tempZip = l.Zip.Length <= 5 ? l.Zip : l.Zip.Substring(0, 5);

                        //add auto items for customer
                        var autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.AutoItemZips).Where(x => x.CustomerId == l.CustomerId).ToList();
                        foreach (var ai in autoItems) {

                            if (string.IsNullOrWhiteSpace(ai.State) && ai.AutoItemZips.Count == 0) {  // add for any location in this customer
                                foreach (var item in ai.AutoItemMappings) {

                                    if (item.Item.Active) {
                                        DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                            LocationId = l.LocationId,
                                            Item = item.Item.Name,
                                            Description = item.Item.Description,
                                            Quantity = qtyToUse
                                        };

                                        var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                        if (exists == null) {
                                            items.Add(li);
                                        }
                                    }
                                }
                            }
                            else if (!string.IsNullOrWhiteSpace(ai.State)) {  //add for any state in this customer
                                if (l.State.ToUpper() == ai.State.ToUpper()) {
                                    foreach (var item in ai.AutoItemMappings) {

                                        if (item.Item.Active) {
                                            DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                                LocationId = l.LocationId,
                                                Item = item.Item.Name,
                                                Description = item.Item.Description,
                                                Quantity = qtyToUse
                                            };

                                            var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                            if (exists == null) {
                                                items.Add(li);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (ai.AutoItemZips.Count > 0 && ai.AutoItemZips.Any(x => x.Zip == tempZip)) {
                                foreach (var item in ai.AutoItemMappings) {

                                    if (item.Item.Active) {
                                        DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                            LocationId = l.LocationId,
                                            Item = item.Item.Name,
                                            Description = item.Item.Description,
                                            Quantity = qtyToUse
                                        };

                                        var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                        if (exists == null) {
                                            items.Add(li);
                                        }
                                    }
                                }
                            }
                        }


                        //add auto items for state
                        autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Where(x => x.State.ToUpper() == l.State.ToUpper() && x.CustomerId == null).ToList();
                        foreach (var ai in autoItems) {
                            foreach (var item in ai.AutoItemMappings) {

                                if (item.Item.Active) {
                                    DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                        LocationId = l.LocationId,
                                        Item = item.Item.Name,
                                        Description = item.Item.Description,
                                        Quantity = qtyToUse
                                    };

                                    var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                    if (exists == null) {
                                        items.Add(li);
                                    }
                                }
                            }
                        }

                        //add auto items for zipcode
                        autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.AutoItemZips).Where(x => x.CustomerId == null && x.AutoItemZips.Any(x => x.Zip == tempZip)).ToList();
                        foreach (var ai in autoItems) {
                            foreach (var item in ai.AutoItemMappings) {
                                if (item.Item.Active) {
                                    DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                        LocationId = l.LocationId,
                                        Item = item.Item.Name,
                                        Description = item.Item.Description,
                                        Quantity = qtyToUse
                                    };

                                    var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                    if (exists == null) {
                                        items.Add(li);
                                    }
                                }
                            }
                        }
                    }

                    _db.AddRange(items);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }

            location.LocationId = l.LocationId;
            return location;
        }


        public async Task<LocationFromCustomer> AddFromCustomer(IIdentity user, long customerId, LocationFromCustomer location, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var customer = _db.Customers.Where(x => x.CustomerId == customerId).FirstOrDefault();

            if (customer == null) {
                return null;
            }

            var endDate = DateTime.Now.AddYears(1);

            if (customer.IsProRated) {
                var lQuery = await _db.Locations
                                .Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == customerId && x.Status == 2)
                                .Select(x => new {
                                    x.EndDate
                                })
                                .ToListAsync();

                if (lQuery.Count > 0) {
                    var mostUsedDate = lQuery.GroupBy(x => x.EndDate).OrderByDescending(x => x.Count()).Select(x => x.Key).FirstOrDefault();
                    endDate = Convert.ToDateTime(mostUsedDate);
                }
            }



            DB.Entities.Location l = new DB.Entities.Location {
                CustomerId = customerId,
                Name = location.Name,
                Attention = location.Attention,
                Address1 = location.Address1,
                Address2 = location.Address2,
                City = location.City,
                State = location.State,
                Zip = location.Zip,
                Phone = location.Phone,
                Status = 1,
                StartDate = DateTime.Now,
                EndDate = endDate,
                InvoiceNumber = "",
                DateToShip = location.DesiredShipDate,
                ShippingCarrier = customer.DefaultShippingCarrier,
                PlanYear = location.PlanYear,
                SpecialInstructions = location.SpecialInstructions,
                IsBadAddress = false,
                IsRenewalRequested = false,
                IsOnHold = false,
                HasInitialAddress = location.HasInitialAddress,
                DateCreated = DateTime.Now,
                DateModifed = DateTime.Now,
                NeedsExport = true,
                IsRenewal = false
            };


            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.Add(l);
                    await _db.SaveChangesAsync();


                    if (location.HasInitialAddress) {

                        DB.Entities.LocationInitialAddress initialAddress = new() {
                            LocationId = l.LocationId,
                            Name = location.NameExtra,
                            Attention = location.AttentionExtra,
                            Address1 = location.Address1Extra,
                            Address2 = location.Address2Extra,
                            City = location.CityExtra,
                            State = location.StateExtra,
                            Zip = location.ZipExtra,
                        };

                        _db.Add(initialAddress);
                        await _db.SaveChangesAsync();
                    }


                    List<DB.Entities.LocationItem> items = new List<DB.Entities.LocationItem>();

                    short qtyToUse = 0;
                    var useAutoItems = (bool)customer.UseAutoAddons;

                    string yearToUse = customer.DefaultPlanYear.ToString();
                    if (string.IsNullOrWhiteSpace(yearToUse))
                    {
                        yearToUse = l.PlanYear.ToString();
                    }

                    if (!string.IsNullOrWhiteSpace(yearToUse))
                    {
                        if (location.EnglishQuantity > 0)
                        {
                            qtyToUse = location.EnglishQuantity;

                            DB.Entities.Item item = _db.Items
                                .Where(x => x.Name == yearToUse + "CPP" + location.EnglishProduct + "50")
                                .AsNoTracking()
                                .FirstOrDefault();
                            if (item != null)
                            {
                                DB.Entities.LocationItem li = new()
                                {
                                    LocationId = l.LocationId,
                                    Item = item.Name,
                                    Description = item.Description,
                                    Quantity = location.EnglishQuantity
                                };
                                items.Add(li);
                            }
                        }

                        if (location.SpanishQuantity > 0)
                        {
                            if (location.SpanishQuantity > qtyToUse)
                            {
                                qtyToUse = location.SpanishQuantity;
                            }

                            DB.Entities.Item item = _db.Items
                                .Where(x => x.Name == yearToUse + "CPP" + location.SpanishProduct + "50SP")
                                .AsNoTracking()
                                .FirstOrDefault();
                            if (item != null)
                            {
                                DB.Entities.LocationItem li = new()
                                {
                                    LocationId = l.LocationId,
                                    Item = item.Name,
                                    Description = item.Description,
                                    Quantity = location.SpanishQuantity
                                };
                                items.Add(li);
                            }
                        }
                    }

                    if (useAutoItems) {
                        //var tempZip = l.Zip.Take(5).ToString();
                        var tempZip = l.Zip.Length <= 5 ? l.Zip : l.Zip.Substring(0, 5);


                        //add auto items for customer
                        var autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.AutoItemZips).Where(x => x.CustomerId == l.CustomerId).ToList();
                        foreach (var ai in autoItems) {

                            if (string.IsNullOrWhiteSpace(ai.State) && ai.AutoItemZips.Count == 0) {  // add for any location in this customer
                                foreach (var item in ai.AutoItemMappings) {

                                    if (item.Item.Active) {
                                        DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                            LocationId = l.LocationId,
                                            Item = item.Item.Name,
                                            Description = item.Item.Description,
                                            Quantity = qtyToUse
                                        };

                                        var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                        if (exists == null) {
                                            items.Add(li);
                                        }
                                    }
                                }
                            }
                            else if (!string.IsNullOrWhiteSpace(ai.State)) {  //add for any state in this customer
                                if (l.State.ToUpper() == ai.State.ToUpper()) {
                                    foreach (var item in ai.AutoItemMappings) {

                                        if (item.Item.Active) {
                                            DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                                LocationId = l.LocationId,
                                                Item = item.Item.Name,
                                                Description = item.Item.Description,
                                                Quantity = qtyToUse
                                            };

                                            var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                            if (exists == null) {
                                                items.Add(li);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (ai.AutoItemZips.Count > 0 && ai.AutoItemZips.Any(x => x.Zip == tempZip)) {  //add for any matching zip in this customer
                                foreach (var item in ai.AutoItemMappings) {

                                    if (item.Item.Active) {
                                        DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                            LocationId = l.LocationId,
                                            Item = item.Item.Name,
                                            Description = item.Item.Description,
                                            Quantity = qtyToUse
                                        };

                                        var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                        if (exists == null) {
                                            items.Add(li);
                                        }
                                    }
                                }
                            }
                        }


                        //add auto items for state
                        autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Where(x => x.State.ToUpper() == l.State.ToUpper() && x.CustomerId == null).ToList();
                        foreach (var ai in autoItems) {
                            foreach (var item in ai.AutoItemMappings) {

                                if (item.Item.Active) {
                                    DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                        LocationId = l.LocationId,
                                        Item = item.Item.Name,
                                        Description = item.Item.Description,
                                        Quantity = qtyToUse
                                    };

                                    var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                    if (exists == null) {
                                        items.Add(li);
                                    }
                                }
                            }
                        }


                        //add auto items for zipcode
                        autoItems = _db.AutoItems.Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.AutoItemZips).Where(x => x.CustomerId == null && x.AutoItemZips.Any(x => x.Zip == tempZip)).ToList();
                        foreach (var ai in autoItems) {
                            foreach (var item in ai.AutoItemMappings) {
                                if (item.Item.Active) {
                                    DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                        LocationId = l.LocationId,
                                        Item = item.Item.Name,
                                        Description = item.Item.Description,
                                        Quantity = qtyToUse
                                    };

                                    var exists = items.Where(x => x.Item == li.Item).FirstOrDefault();
                                    if (exists == null) {
                                        items.Add(li);
                                    }
                                }
                            }
                        }
                    }

                    _db.AddRange(items);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }

            location.LocationId = l.LocationId;

            string englishProduct = "";
            string spanishProduct = "";

            if (location.EnglishQuantity > 0) {
                englishProduct = customer.DefaultPlanYear.ToString() + "CPP" + location.EnglishProduct + "50, Qty: " + location.EnglishQuantity;
            }

            if (location.SpanishQuantity > 0) {
                spanishProduct = customer.DefaultPlanYear.ToString() + "CPP" + location.SpanishProduct + "50SP, Qty: " + location.SpanishQuantity;
            }


            EmailMessage em = new() {
                Type = EmailType.AdminLocationCreate,
            };

            em.Subject = "New Location created - " + location.Name;

            em.Message = "<div>The following location has been created by customer " + customer.Name + ".  Please go to the Fulfill Orders page to view this request:<br><br>";
            em.Message += $"Created by: {user?.Name}";
            em.Message += "LocationId: " + location.LocationId.ToString() + "<br>";
            em.Message += "Name: " + location.Name + "<br>";
            em.Message += "Address: " + location.Address1 + ", " + location.City + ", " + location.State + " " + location.Zip + "<br>";

            if (!string.IsNullOrWhiteSpace(englishProduct)) {
                em.Message += "English Posters: " + englishProduct + "<br>";
            }

            if (!string.IsNullOrWhiteSpace(spanishProduct)) {
                em.Message += "Spanish Posters: " + spanishProduct + "<br>";
            }

            em.Message += "Special Instructions: " + location.SpecialInstructions + "<br>";

            em.Message += "</div>";

            await emailService.SendEmailAsync(em);



            return location;
        }

        public async Task<bool> TryAddInitialAddress(LocationInitialAddress address)
        {
            if (address == null)
            {
                return false;
            }

            await using DB.CPPContext db = new(_options);

            DB.Entities.Location location = await db.Locations
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.LocationId == address.LocationId);
            if (location == null)
            {
                return false;
            }

            await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

            DB.Entities.LocationInitialAddress dbAddress = new()
            {
                LocationId = address.LocationId,
                Name = address.Name,
                Attention = address.Attention,
                Address1 = address.Address1,
                Address2 = address.Address2,
                City = address.City,
                State = address.State,
                Zip = address.Zip
            };
            await db.AddAsync(dbAddress);

            if (location.HasInitialAddress != true)
            {
                location.HasInitialAddress = true;
                db.Update(location);
            }

            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            address.LocationInitialAddressId = dbAddress.LocationInitialAddressId;

            return true;
        }

        public async Task<List<PrintCountItem>> CountUpload(List<ValidationContainer<NetSuiteOrderExportImport>> records, int countType) {
            List<PrintCountItem> results = new List<PrintCountItem>();

            List<ValidationContainer<NetSuiteOrderExportImport>> recsToProcess;
            if (countType == 1) { //additions
                recsToProcess = records.Where(x => x.Data.Action.ToUpper() == "A").ToList();
            }
            else {  //updates
                recsToProcess = records.Where(x => x.Data.Action.ToUpper() == "U").ToList();
            }

            foreach (var loc in recsToProcess) {
                loc.Data.Items.Where(i => i.Value.Qty > 0).Select(i => new PrintCountItem {
                    Item = i.Value.Item,
                    Description = i.Value.Desc,
                    Quantity = i.Value.Qty
                }).ToList().ForEach(i => {
                    var exists = results.Where(x => x.Item == i.Item).FirstOrDefault();

                    if (exists != null) {
                        exists.Quantity += i.Quantity;
                    }
                    else {
                        results.Add(i);
                    }
                });
            }

            results = results.OrderBy(x => x.Item).ThenBy(x => x.Description).ToList();

            return results;
        }

        public async Task<List<PrintCountItem>> CountSalesItems(List<SalesItemsUploadValidated> records, int countType) {
            List<PrintCountItem> results = new List<PrintCountItem>();

            List<SalesItemsUploadValidated> recsToProcess;
            if (countType == 1) { //additions
                recsToProcess = records.Where(x => x.State.Trim().ToUpper() != "CA").ToList();
            }
            else {  //updates
                recsToProcess = records.Where(x => x.State.Trim().ToUpper() == "CA").ToList();
            }

            foreach (var loc in recsToProcess) {
                for (var i = 1; i <= 20; i++) {
                    var q = (short?)loc["Qty" + i.ToString()];
                    var d = (string)loc["Desc" + i.ToString()];
                    var m = (string)loc["Item" + i.ToString()];

                    if (q != null && q > 0) {
                        PrintCountItem pci = new PrintCountItem {
                            Item = m,
                            Description = d,
                            Quantity = (int)q
                        };

                        var exists = results.Where(x => x.Item == pci.Item).FirstOrDefault();

                        if (exists != null) {
                            exists.Quantity += pci.Quantity;
                        }
                        else {
                            results.Add(pci);
                        }
                    }
                }
            }

            results = results.OrderBy(x => x.Item).ThenBy(x => x.Description).ToList();

            return results;
        }

        public async Task<UploadResult> ProcessMultiFromUpload(List<ValidationContainer<NetSuiteOrderExportImport>> records) {
            var results = new UploadResult();
            
            foreach (var r in records)
            {
                await using var db = new DB.CPPContext(_options);

                var loc = r.Data;
                var location = db.Locations
                    .Include(x => x.LocationItems)
                    .Include(x => x.Customer)
                        .ThenInclude(x => x.AddressGroups)
                    .FirstOrDefault(x => x.LocationId == loc.LocationId);

                if (location != null)
                {
                    location.Status = loc.Status ?? 0;
                    location.StartDate = loc.SubscriptionStartDate;
                    location.OriginalSubscriptionDate = loc.LocationStartDate;
                    location.EndDate = loc.SubscriptionEndDate;
                    location.InvoiceNumber = loc.InvoiceNumber;
                    location.PlanYear = byte.TryParse(loc.PlanYear, out byte planYear) ? planYear : null;
                    location.Name = loc.Name;
                    location.Attention = loc.Attention;
                    location.Address1 = loc.Address1;
                    location.Address2 = loc.Address2;
                    location.City = loc.City;
                    location.State = loc.State;
                    location.Zip = loc.Zip;
                    location.Phone = loc.Phone;
                    location.SpecialInstructions = loc.SpecialInstructions;
                    location.PurchaseOrder = loc.PurchaseOrder;
                    location.IsOnHold = false;
                    location.IsRenewal = false;

                    location.DateModifed = DateTime.Now;

                    db.RemoveRange(location.LocationItems);

                    loc.Items
                        .Where(k =>
                            !string.IsNullOrWhiteSpace(k.Value.Item)
                            && !string.IsNullOrWhiteSpace(k.Value.Desc)
                            && k.Value.Qty > 0
                        )
                        .Select(i =>
                        {
                            var item = new DB.Entities.LocationItem
                            {
                                Item = i.Value.Item,
                                Description = i.Value.Desc,
                                Quantity = (short)i.Value.Qty
                            };

                            return item;
                        })
                        .ToList()
                        .ForEach(i => location.LocationItems.Add(i));

                    if (!string.IsNullOrWhiteSpace(loc.AddressGroup))
                    {
                        DB.Entities.AddressGroup addressGroup =
                            location.Customer.AddressGroups.FirstOrDefault(ag => string.Equals(ag.Name, loc.AddressGroup));
                        if (addressGroup == null)
                        {
                            addressGroup = new()
                            {
                                CustomerId = location.CustomerId,
                                Name = loc.AddressGroup,
                            };

                            await db.AddAsync(addressGroup);
                            await db.SaveChangesAsync();
                        }

                        location.AddressGroupId = addressGroup.AddressGroupId;
                    }

                    db.Update(location);
                    await db.SaveChangesAsync();
                }

                results.RecordsUpdated += 1;
            }

            return results;
        }

        public async Task<UploadResult> ProcessFromUpload(List<ValidationContainer<NetSuiteOrderExportImport>> records) {
            await using var db = new DB.CPPContext(_options);
            var results = new UploadResult();
            var updateCustomer = false;
            var anyRenewals = false;

            var shippingMethods = _lookupsRepo.ShippingMethods();

            if (!long.TryParse(records.FirstOrDefault()?.Data.CPPCustId, out long customerId)) {
                return results;
            }
            
            var customer = db.Customers
                .FirstOrDefault(x => x.CustomerId == customerId);

            foreach (var r in records) {
                var loc = r.Data;

                string action = loc.Action.ToUpper();

                if (action == "A") {
                    var location = new DB.Entities.Location {
                        CustomerId = customer.CustomerId,
                        Status = loc.Status ?? 0,
                        StartDate = loc.SubscriptionStartDate,
                        OriginalSubscriptionDate = loc.LocationStartDate,
                        EndDate = loc.SubscriptionEndDate,
                        InvoiceNumber = loc.InvoiceNumber,
                        PlanYear = byte.TryParse(loc.PlanYear, out byte planYear) ? planYear : null,
                        Name = loc.Name,
                        Attention = loc.Attention,
                        Address1 = loc.Address1,
                        Address2 = loc.Address2,
                        City = loc.City,
                        State = loc.State,
                        Zip = loc.Zip,
                        Phone = loc.Phone,
                        SpecialInstructions = loc.SpecialInstructions,
                        CustomCode = loc.CustomCode,
                        ShippingCarrier = !string.IsNullOrEmpty(loc.ShipMethod) ? shippingMethods.FirstOrDefault(x => x.Text == loc.ShipMethod)?.Value : null,
                        PurchaseOrder = loc.PurchaseOrder,
                        DateToShip = DateTime.Now,
                        IsBadAddress = false,
                        IsRenewalRequested = false,
                        HasInitialAddress = false,
                        IsOnHold = false,
                        IsImported = true,
                        DateCreated = DateTime.Now,
                        DateModifed = DateTime.Now,
                        NeedsExport = true,
                        IsRenewal = false
                    };

                    if (location.Status == 1 && loc.ShipLaterDate.HasValue)
                    {
                        location.DateToShip = loc.ShipLaterDate;
                    }

                    if (customer.SubscriptionEndDate != loc.SubscriptionEndDateEntered) {
                        customer.SubscriptionEndDate = loc.SubscriptionEndDateEntered;
                        updateCustomer = true;
                    }

                    var items = loc.Items
                        .Where(k => !string.IsNullOrWhiteSpace(k.Value.Item) &&
                                    !string.IsNullOrWhiteSpace(k.Value.Desc) &&
                                    k.Value.Qty > 0)
                        .Select(i => {
                            var item = new DB.Entities.LocationItem
                            {
                                Item = i.Value.Item,
                                Description = i.Value.Desc,
                                Quantity = (short)i.Value.Qty
                            };

                            return item;
                        })
                        .ToList();

                    await using (var db2 = new DB.CPPContext(_options)) {
                        await using var transaction = await db.Database.BeginTransactionAsync();
                        try {
                            if (!string.IsNullOrWhiteSpace(loc.AddressGroup))
                            {
                                DB.Entities.AddressGroup addressGroup = await db.AddressGroups
                                    .FirstOrDefaultAsync(ag => ag.CustomerId == customer.CustomerId &&
                                                               string.Equals(ag.Name, loc.AddressGroup));
                                if (addressGroup == null)
                                {
                                    addressGroup = new()
                                    {
                                        CustomerId = location.CustomerId,
                                        Name = loc.AddressGroup,
                                    };

                                    await db2.AddAsync(addressGroup);
                                    await db2.SaveChangesAsync();
                                }

                                location.AddressGroupId = addressGroup.AddressGroupId;
                            }

                            db2.Add(location);
                            await db2.SaveChangesAsync();

                            foreach (var item in items) {
                                item.LocationId = location.LocationId;
                            }

                            short qtyToUse = 0;

                            var useAutoItems = (bool)customer.UseAutoAddons;

                            //find a cpp item for quantity
                            //var cppItems = items.Where(x => EF.Functions.Like(x.Item, "_CPP__") || EF.Functions.Like(x.Item, "_CPP__SP")).ToList();
                            var cppItems = items.Where(x => _cpp.IsMatch(x.Item) || _cppsp.IsMatch(x.Item)).ToList();

                            if (cppItems.Count > 0) {
                                foreach (var i in cppItems) {
                                    if (i.Quantity > qtyToUse) {
                                        qtyToUse = i.Quantity;
                                    }
                                }
                            }

                            if (qtyToUse > 0 && useAutoItems) {
                                var tempZip = location.Zip[..Math.Min(location.Zip.Length, 5)];
                                var autoItems = db2.AutoItems
                                    .Include(x => x.AutoItemMappings)
                                    .ThenInclude(x => x.Item)
                                    .Include(x => x.AutoItemZips)
                                    .Where(x => (x.CustomerId == null || x.CustomerId == location.CustomerId) &&
                                                (x.State == null || x.State.ToUpper() == location.State.ToUpper()) &&
                                                (x.AutoItemZips.Count == 0 || x.AutoItemZips.Any(z => z.Zip == tempZip)))
                                    .ToList();
                                foreach (var ai in autoItems) {
                                    foreach (var item in ai.AutoItemMappings) {
                                        if (item.Item.Active) {
                                            DB.Entities.LocationItem li = new DB.Entities.LocationItem {
                                                LocationId = location.LocationId,
                                                Item = item.Item.Name,
                                                Description = item.Item.Description,
                                                Quantity = qtyToUse
                                            };

                                            var exists = items.FirstOrDefault(x => x.Item == li.Item);
                                            if (exists == null) {
                                                items.Add(li);
                                            }
                                        }
                                    }
                                }
                            }

                            db2.AddRange(items);
                            await db2.SaveChangesAsync();

                            transaction.Commit();
                        }
                        catch {
                            transaction.Rollback();
                            throw;
                        }
                    }

                    results.RecordsAdded += 1;
                }
                else if (action == "U" || action == "R" || action == "B") {
                    await using (var db2 = new DB.CPPContext(_options)) {
                        var isRenewal = action == "R";
                        if (isRenewal) {
                            anyRenewals = true;
                        }

                        var location = db.Locations
                            .Include(x => x.LocationItems)
                            .FirstOrDefault(x => x.LocationId == loc.LocationId);

                        if (location != null) {
                            location.Status = loc.Status ?? 0;
                            location.StartDate = loc.SubscriptionStartDate;
                            location.OriginalSubscriptionDate = loc.LocationStartDate;
                            location.EndDate = loc.SubscriptionEndDate;
                            location.InvoiceNumber = loc.InvoiceNumber;
                            location.PlanYear = byte.TryParse(loc.PlanYear, out byte planYear) ? planYear : null;
                            location.Name = loc.Name;
                            location.Attention = loc.Attention;
                            location.Address1 = loc.Address1;
                            location.Address2 = loc.Address2;
                            location.City = loc.City;
                            location.State = loc.State;
                            location.Zip = loc.Zip;
                            location.Phone = loc.Phone;
                            location.SpecialInstructions = loc.SpecialInstructions;
                            location.PurchaseOrder = loc.PurchaseOrder;
                            location.CustomCode = loc.CustomCode;
                            location.DateModifed = DateTime.Now;
                            location.NeedsExport = true;
                            location.IsRenewal = isRenewal;
                            location.ShippingCarrier = !string.IsNullOrEmpty(loc.ShipMethod) ? shippingMethods.FirstOrDefault(x => x.Text == loc.ShipMethod)?.Value : null;

                            if (isRenewal && customer.SubscriptionEndDate != loc.SubscriptionEndDateEntered) {
                                customer.SubscriptionEndDate = loc.SubscriptionEndDateEntered;
                                updateCustomer = true;
                            }

                            db2.RemoveRange(location.LocationItems);

                            loc.Items
                                .Where(k => !string.IsNullOrWhiteSpace(k.Value.Item) &&
                                            !string.IsNullOrWhiteSpace(k.Value.Desc) &&
                                            k.Value.Qty > 0)
                                .Select(i => {
                                    var item = new DB.Entities.LocationItem
                                    {
                                        Item = i.Value.Item,
                                        Description = i.Value.Desc,
                                        Quantity = (short)i.Value.Qty
                                    };

                                    return item;
                                })
                                .ToList()
                                .ForEach(i => location.LocationItems.Add(i));

                            if (!string.IsNullOrWhiteSpace(loc.AddressGroup))
                            {
                                DB.Entities.AddressGroup addressGroup = await db.AddressGroups
                                    .FirstOrDefaultAsync(ag => ag.CustomerId == customer.CustomerId &&
                                                               string.Equals(ag.Name, loc.AddressGroup));
                                if (addressGroup == null)
                                {
                                    addressGroup = new()
                                    {
                                        CustomerId = location.CustomerId,
                                        Name = loc.AddressGroup,
                                    };

                                    await db2.AddAsync(addressGroup);
                                    await db2.SaveChangesAsync();
                                }

                                location.AddressGroupId = addressGroup.AddressGroupId;
                            }

                            db2.Update(location);
                            await db2.SaveChangesAsync();

                            // update shipment queue with any changes
                            var queueItems = await db2.ShipmentQueues.Where(x => x.LocationId == location.LocationId).ToListAsync();

                            foreach (var item in queueItems) {
                                var inLocation = location.LocationItems.FirstOrDefault(x => x.Item == item.Item);

                                if (inLocation != null) {
                                    item.Quantity = inLocation.Quantity;
                                    db2.Update(item);
                                }
                                else {
                                    db2.Remove(item);
                                }
                            }

                            await db2.SaveChangesAsync();

                            // add bill-only transactions
                            if (action == "B")
                            {
                                await CreateFulfillmentOrder(
                                    FulfillmentOrderType.BillOnly,
                                    location,
                                    location.LocationItems.ToList());
                            }
                        }

                        results.RecordsUpdated += 1;
                    }
                }
                else if (action == "D") {
                    await using (var db2 = new DB.CPPContext(_options)) {
                        var location = db2.Locations.FirstOrDefault(x => x.LocationId == loc.LocationId);

                        if (location != null) {
                            location.Status = 0;
                            location.IsBadAddress = false;
                            location.InactiveDate = loc.InactiveDate;
                            db2.Update(location);

                            var queue = db2.ShipmentQueues.Where(x => x.LocationId == loc.LocationId).ToList();

                            if (queue != null && queue.Count > 0) {
                                db2.RemoveRange(queue);
                            }

                            await db2.SaveChangesAsync();

                            results.RecordsDeleted += 1;
                        }
                    }
                }
            }

            if (updateCustomer) {
                db.Update(customer);
                await db.SaveChangesAsync();
            }

            if (anyRenewals) {
                await CreateFulfillmentRenewalFromRenewals();
            }

            return results;
        }

        public async Task<PricingUploadResult> ProcessPricingFromUpload(List<ValidationContainer<NetSuiteOrderExportImport>> records)
        {
            await using var db = new DB.CPPContext(_options);

            PricingUploadResult result = new();

            Dictionary<long, DB.Entities.Customer> customers = new();
            Dictionary<long, DB.Entities.Pricing> pricings = new();
            Dictionary<string, DB.Entities.PricingItem> pricingItems = new();

            foreach (var record in records)
            {
                if (!long.TryParse(record.Data.CPPCustId ?? string.Empty, out long customerId))
                {
                    continue;
                }
                if (!customers.TryGetValue(customerId, out DB.Entities.Customer customer))
                {
                    customer = await db.Customers.AsNoTracking()
                        .FirstOrDefaultAsync(c => c.CustomerId == customerId);
                    if (customer == null)
                    {
                        continue;
                    }

                    customers.Add(customerId, customer);
                }
                if (!pricings.TryGetValue(customer.CustomerId, out DB.Entities.Pricing pricing))
                {
                    pricing = await db.Pricings.AsNoTracking()
                        .FirstOrDefaultAsync(p => p.CustomerId == customer.CustomerId);
                    if (pricing == null)
                    {
                        pricing = new DB.Entities.Pricing
                        {
                            Customer = customer
                        };

                        ++result.RecordsAdded;
                    }
                    else
                    {
                        ++result.RecordsUpdated;
                    }

                    pricings.Add(customer.CustomerId, pricing);
                }

                foreach (NetSuiteOrderItemExport item in record.Data.Items.Select(i => i.Value))
                {
                    await SetPrice(customer, pricing, item.Item, item.Price);
                }
                
                if (record.Data.ShippingCost > decimal.Zero)
                {
                    pricing.NewOrderShippingCost = record.Data.ShippingCost.Value;
                }
            }

            db.UpdateRange(pricings.Select(p => p.Value));
            db.UpdateRange(pricingItems.Select(pi => pi.Value));
            await db.SaveChangesAsync();

            CacheHelper.Reset(CacheKeys.PricingItems);

            return result;

            async Task SetPrice(
                DB.Entities.Customer customer,
                DB.Entities.Pricing pricing,
                string item,
                decimal? price)
            {
                pricing.SetPrice(item, price, out bool addCustomItem);
                if (addCustomItem)
                {
                    if (!pricingItems.TryGetValue(item, out DB.Entities.PricingItem pricingItem))
                    {
                        pricingItem = await db.PricingItems.AsNoTracking()
                            .FirstOrDefaultAsync(pi => pi.CustomerId == customer.CustomerId &&
                                                       pi.Name == item);
                        if (pricingItem == null)
                        {
                            pricingItem = new DB.Entities.PricingItem
                            {
                                Customer = customer,
                                Name = item
                            };

                            ++result.ItemRecordsAdded;
                        }
                        else
                        {
                            ++result.ItemRecordsUpdated;
                        }

                        pricingItems.Add(item, pricingItem);
                    }

                    pricingItem.Price = price.GetValueOrDefault();
                }
            }
        }

        public async Task<LocationEmailsUploadResult> ProcessEmailsFromUpload(
            List<LocationEmailsUploadValidated> records)
        {
            await using DB.CPPContext db = new(_options);

            LocationEmailsUploadResult result = new();

            List<DB.Entities.Location> locations = new();

            foreach (LocationEmailsUploadValidated record in records)
            {
                DB.Entities.Location location = await db.Locations
                    .FirstOrDefaultAsync(l => l.LocationId == record.LocationId &&
                                              l.CustomerId == record.CPPCustId);
                if (location == null)
                {
                    continue;
                }

                location.QRCodeEmail = record.QRCodeEmail;
                location.BillToEmail = record.BillToEmail;
                location.BillToEmailCC1 = record.EmailCC1;
                location.BillToEmailCC2 = record.EmailCC2;
                location.BillToEmailCC3 = record.EmailCC3;
                location.BillToEmailCC4 = record.EmailCC4;
                location.BillToEmailCC5 = record.EmailCC5;

                locations.Add(location);

                result.RecordsUpdated++;
            }

            db.UpdateRange(locations);
            await db.SaveChangesAsync();

            return result;
        }

        public async Task<bool> RenewRequestFromCustomer(IIdentity user, long customerId, List<Generic.Item> items, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);


            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            var customer = await _db.Customers.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();

            if (customer == null) {
                return false;
            }

            foreach (var l in items) {
                var location = await _db.Locations.Where(x => x.CustomerId == customerId && x.LocationId == l.Id).FirstOrDefaultAsync();

                if (location != null) {
                    location.IsRenewalRequested = true;

                    locations.Add(location);
                }
            }

            _db.UpdateRange(locations);
            await _db.SaveChangesAsync();


            EmailMessage em = new() {
                Type = EmailType.AdminRenewalRequest,
            };

            em.Subject = "Renewal Requested - " + customer.Name;

            em.Message = "<div>Customer " + customer.Name + " has requested to renew the following locations.  Please go to the Bulk Edit page to view these requests:<br><br>Location Id(s):<br>";
            em.Message += $"Requested by: {user?.Name}<br><br>";
            foreach (var i in items) {
                em.Message += i.Id.ToString() + "<br>";
            }

            em.Message += "</div>";

            await emailService.SendEmailAsync(em);


            return true;
        }



        public async Task<bool> EditFromCustomer(long customerId, long locationId, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations.Where(x => x.CustomerId == customerId && x.LocationId == locationId).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            //location.IsBadAddress = false;

            location.NeedsExport = true;

            _db.Update(location);
            patch.ApplyTo(location);


            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> BadAddressFromCustomer(IIdentity user, long customerId, long locationId, int actionId, JsonPatchDocument patch, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations.Where(x => x.CustomerId == customerId && x.LocationId == locationId).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            location.IsBadAddress = false;
            location.NeedsExport = true;

            _db.Update(location);

            if (actionId == 1) { //reship
                var lastShipment = await _db.ShippedOrders
                    .Include(x => x.Location)
                    .Include(x => x.ShippedOrderItems)
                    .Where(x => x.LocationId == location.LocationId && x.Status == ShippedOrderStatus.Shipped.ToByte() && x.IsRenewal != true)
                    .OrderByDescending(x => x.DateProcessed)
                    .FirstOrDefaultAsync();

                DB.Entities.ShippedOrder so = new() {
                    LocationId = lastShipment.Location.LocationId,
                    CustomerId = lastShipment.Location.CustomerId,
                    InvoiceNumber = lastShipment.InvoiceNumber,
                    Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                    Name = lastShipment.Name,
                    Attention = lastShipment.Attention,
                    Address1 = lastShipment.Address1,
                    Address2 = lastShipment.Address2,
                    City = lastShipment.City,
                    State = lastShipment.State,
                    Zip = lastShipment.Zip,
                    Phone = lastShipment.Phone,
                    DateProcessed = DateTime.Now,
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    ShipmentName = lastShipment.ShipmentName,
                    IsReship = true,
                    NeedsExport = true,
                    OrderType = ShippedOrderType.Reship.ToInt()
                };

                _db.ShippedOrders.Add(so);

                List<DB.Entities.ShippedOrderItem> soItems = new List<DB.Entities.ShippedOrderItem>();

                foreach (var psi in lastShipment.ShippedOrderItems) {
                    DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                        ShippedOrder = so,
                        Item = psi.Item,
                        Quantity = psi.Quantity,
                        Description = psi.Description
                    };

                    soItems.Add(soi);
                }

                _db.ShippedOrderItems.AddRange(soItems);
            }
            else if (actionId == 2) {  //update address and reship
                patch.ApplyTo(location);

                var lastShipment = await _db.ShippedOrders
                                                .Include(x => x.Location)
                                                .Include(x => x.ShippedOrderItems)
                                                .Where(x => x.LocationId == location.LocationId && x.Status == ShippedOrderStatus.Shipped.ToByte() && x.IsRenewal != true)
                                                .OrderByDescending(x => x.DateProcessed)
                                                .FirstOrDefaultAsync();

                DB.Entities.ShippedOrder so = new() {
                    LocationId = lastShipment.Location.LocationId,
                    CustomerId = lastShipment.Location.CustomerId,
                    InvoiceNumber = lastShipment.InvoiceNumber,
                    Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                    Name = location.Name,
                    Attention = location.Attention,
                    Address1 = location.Address1,
                    Address2 = location.Address2,
                    City = location.City,
                    State = location.State,
                    Zip = location.Zip,
                    Phone = location.Phone,
                    DateProcessed = DateTime.Now,
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    ShipmentName = lastShipment.ShipmentName,
                    IsReship = true,
                    NeedsExport = true,
                    OrderType = ShippedOrderType.Reship.ToInt()
                };

                _db.ShippedOrders.Add(so);

                List<DB.Entities.ShippedOrderItem> soItems = new List<DB.Entities.ShippedOrderItem>();

                foreach (var psi in lastShipment.ShippedOrderItems) {
                    DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                        ShippedOrder = so,
                        Item = psi.Item,
                        Quantity = psi.Quantity,
                        Description = psi.Description
                    };

                    soItems.Add(soi);
                }

                _db.ShippedOrderItems.AddRange(soItems);

                EmailMessage em = new() {
                    Type = EmailType.AdminReshipmentRequest,
                };

                em.Subject = "Reship - " + location.Name;

                em.Message = "<div>The following location has requested a reshipment and updated their address.  Please make sure to invoice for the reshipment<br><br>";
                em.Message += $"Requested by: {user?.Name}<br><br>";
                em.Message += "LocationId: " + location.LocationId.ToString() + "<br>";
                em.Message += "Name: " + location.Name + "<br>";
                em.Message += "Address " + location.Address1 + ", " + location.City + ", " + location.State + " " + location.Zip + "<br><br>";
                em.Message += "Items: <br>";

                foreach (var psi in so.ShippedOrderItems) {
                    DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                        ShippedOrder = so,
                        Item = psi.Item,
                        Quantity = psi.Quantity,
                        Description = psi.Description
                    };

                    em.Message += "[" + psi.Quantity + "]  " + psi.Item + " - " + psi.Description + "<br>";
                }

                em.Message += "</div>";

                await emailService.SendEmailAsync(em);
            }
            else if (actionId == 3) { // just update address
                patch.ApplyTo(location);
            }
            else if (actionId == 4) {
                location.Status = 0;
                location.IsBadAddress = false;
            }

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddItemsFromCustomer(long customerId, long locationId, short newQty) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                                    .Include(x => x.LocationItems)
                                    .Where(x => x.CustomerId == customerId && x.LocationId == locationId).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            foreach (var item in location.LocationItems) {
                item.Quantity = Convert.ToInt16(item.Quantity + newQty);
            }

            _db.Update(location);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditItemsFromCustomer(long customerId, long locationId, List<ItemCountFromCustomer> items) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                                    .Include(x => x.LocationItems)
                                    .Where(x => x.CustomerId == customerId && x.LocationId == locationId).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }


            foreach (var item in items) {
                var i = location.LocationItems.Where(x => x.ItemId == item.ItemId).FirstOrDefault();

                if (i != null)
                    i.Quantity = item.Quantity;
            }

            _db.Update(location);

            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> ReplaceFromCustomer(IIdentity user, long customerId, long locationId, LocationReplacementRequest request, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                .Include(x => x.LocationItems)
                .Where(x => x.CustomerId == customerId && x.LocationId == locationId)
                .FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            if (request.EditPatch.Operations != null && request.EditPatch.Operations.Count > 0) {
                location.IsBadAddress = false;
                location.NeedsExport = true;

                _db.Update(location);
                request.EditPatch.ApplyTo(location);

                await _db.SaveChangesAsync();
            }


            EmailMessage em = new() {
                Type = EmailType.AdminReplacementRequest,
            };

            em.Subject = "Replacement Request - " + location.Name;

            em.Message = "<div>The following location has requested a replacement poster(s).  Please go to the Fulfill Replacements page to view this request:<br><br>";
            em.Message += $"Requested by: {user?.Name}<br><br>";
            em.Message += "LocationId: " + location.LocationId.ToString() + "<br>";
            em.Message += "Name: " + location.Name + "<br>";
            em.Message += "Address " + location.Address1 + ", " + location.City + ", " + location.State + " " + location.Zip + "<br>";

            foreach (LocationReplacementRequestItem item in request.Items)
            {
                var locationItem = location.LocationItems.FirstOrDefault(li => li.LocationItemId == item.ItemId);
                if (locationItem != null)
                {
                    em.Message += $"<br>Item: {locationItem.Item} | Quantity: {item.Quantity}<br>";
                }
            }

            em.Message += "</div>";

            await emailService.SendEmailAsync(em);



            return await OrderReplacements(location, request.Items);
        }



        public async Task<bool> ReplaceApprovalFromCustomer(long customerId, long locationId, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                                    .Include(x => x.LocationItems)
                                    .Include(x => x.Customer)
                                        .ThenInclude(x => x.CustomerLogins)
                                    .Where(x => x.CustomerId == customerId && x.LocationId == locationId).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }


            EmailMessage em = new() {
                Type = EmailType.ReplacementApprovalRequest,
            };

            var users = location.Customer.CustomerLogins.Where(x => x.SendNotifications == true).ToList();

            foreach (var user in users) {
                if (!string.IsNullOrWhiteSpace(user.Email)) {
                    em.To = user.Email;

                    em.Subject = "Replacement Poster Order Approval Required - " + location.Name;

                    em.Message = "<div>The following location has requested a replacement poster(s), but one has recently been sent.<br><br>  If you would like to order this replacement anyway, please do so through the admin portal on the <a href='https://www.complianceprotectionplan.com/locations/replace/" + locationId + "'>Compliance Protection Plan Website</a><br><br>";

                    em.Message += "LocationId: " + location.LocationId.ToString() + "<br>";
                    em.Message += "Name: " + location.Name + "<br>";
                    em.Message += "Address: " + location.Address1 + ", " + location.City + ", " + location.State + " " + location.Zip + "<br><br>";
                    em.Message += "Current Posters:<br>";
                    foreach (var item in location.LocationItems) {
                        em.Message += "[" + item.Quantity + "]  " + item.Item + " - " + item.Description + "<br>";
                    }
                    em.Message += "</div>";

                    await emailService.SendEmailAsync(em);
                }
            }

            return true;
        }


        public async Task<bool> OrderReplacementsFromAdmin(long locationId, List<LocationReplacementRequestItem> items, bool noBill) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                .Include(x => x.LocationItems)
                .Where(x => x.LocationId == locationId)
                .FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            return await OrderReplacements(location, items, noBill);
        }

        public async Task<bool> OrderReplacements(DB.Entities.Location location, List<LocationReplacementRequestItem> items, bool noBill = false) {
            using var _db = new DB.CPPContext(_options);

            if (items.Count > 0) {
                var replacement = new DB.Entities.ReplacementOrder() {
                    LocationId = location.LocationId,
                    CustomerId = location.CustomerId,
                    RequestDate = DateTime.Now,
                    InvoiceNumber = "",
                    Name = location.Name,
                    Attention = location.Attention,
                    Address1 = location.Address1,
                    Address2 = location.Address2,
                    City = location.City,
                    State = location.State,
                    Zip = location.Zip,
                    ShippingCarrier = location.ShippingCarrier,
                    Phone = location.Phone,
                    SpecialInstructions = location.SpecialInstructions,
                    IsShipped = false,
                    CustomCode = location.CustomCode,
                    AddressGroupId = location.AddressGroupId,
                    PurchaseOrder = location.PurchaseOrder,
                    ShippingCost = location.ShippingCost
                };

                if (noBill) {
                    replacement.DoNotBill = true;
                }

                using (var transaction = await _db.Database.BeginTransactionAsync()) {
                    try {
                        _db.Add(replacement);
                        await _db.SaveChangesAsync();


                        List<DB.Entities.ReplacementOrderItem> newItems = new List<DB.Entities.ReplacementOrderItem>();
                        foreach (var item in items) {

                            var i = location.LocationItems.Where(x => x.LocationItemId == item.ItemId).FirstOrDefault();
                            if (i != null) {
                                DB.Entities.ReplacementOrderItem roi = new DB.Entities.ReplacementOrderItem {
                                    ReplacementOrderId = replacement.ReplacementOrderId,
                                    Item = i.Item,
                                    Description = i.Description,
                                    Quantity = item.Quantity
                                };
                                newItems.Add(roi);
                            }
                        }

                        _db.AddRange(newItems);
                        await _db.SaveChangesAsync();

                        transaction.Commit();
                    }
                    catch {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return true;
        }

        public async Task<bool> CreateUpdateOrderFromAdmin(
            long locationId,
            List<UpdateOrderRequestItem> items,
            bool noBill)
        {
            await using var db = new DB.CPPContext(_options);

            var location = await db.Locations
                .Include(x => x.LocationItems)
                .Where(x => x.LocationId == locationId)
                .FirstOrDefaultAsync();
            if (location == null)
            {
                return false;
            }

            return await CreateUpdateOrder(location, items, noBill);
        }

        public async Task<bool> CreateUpdateOrder(
            DB.Entities.Location location,
            List<UpdateOrderRequestItem> items,
            bool noBill = false)
        {
            await using DB.CPPContext db = new(_options);

            if (items.Count > 0)
            {
                DB.Entities.UpdateOrder update = new()
                {
                    LocationId = location.LocationId,
                    CustomerId = location.CustomerId,
                    RequestDate = DateTime.Now,
                    InvoiceNumber = "",
                    Name = location.Name,
                    Attention = location.Attention,
                    Address1 = location.Address1,
                    Address2 = location.Address2,
                    City = location.City,
                    State = location.State,
                    Zip = location.Zip,
                    ShippingCarrier = location.ShippingCarrier,
                    Phone = location.Phone,
                    SpecialInstructions = location.SpecialInstructions,
                    IsShipped = false,
                    CustomCode = location.CustomCode,
                    AddressGroupId = location.AddressGroupId,
                    PurchaseOrder = location.PurchaseOrder,
                    ShippingCost = location.ShippingCost,
                };

                if (noBill)
                {
                    update.DoNotBill = true;
                }

                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                db.Add(update);
                await db.SaveChangesAsync();

                List<DB.Entities.UpdateOrderItem> newItems = new();
                foreach (var item in items)
                {
                    var i = location.LocationItems.FirstOrDefault(x => x.LocationItemId == item.ItemId);
                    if (i != null)
                    {
                        DB.Entities.UpdateOrderItem uoi = new()
                        {
                            UpdateOrderId = update.UpdateOrderId,
                            Item = i.Item,
                            Description = i.Description,
                            Quantity = item.Quantity
                        };
                        newItems.Add(uoi);
                    }
                }

                db.AddRange(newItems);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            return true;
        }

        public async Task<bool> DisableFromCustomer(IIdentity user, long customerId, long locationId, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations
                                        .Include(x => x.Customer)
                                        .Where(x => x.CustomerId == customerId && x.LocationId == locationId)
                                        .FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            // statuses
            // 0 = Inactive
            // 1 = New
            // 2 = Active
            // 3 = Did Not Renew

            location.Status = 0;
            location.IsBadAddress = false;
            _db.Update(location);

            var queue = _db.ShipmentQueues.Where(x => x.LocationId == location.LocationId).ToList();

            if (queue != null && queue.Count > 0) {
                _db.RemoveRange(queue);
            }

            await _db.SaveChangesAsync();


            EmailMessage em = new() {
                Type = EmailType.AdminLocationInactivate,
            };

            em.Subject = "Customer Inactivated Address - " + location.Name;

            em.Message = "<div>The following location has been inactivated by the customer in the customer portal:<br><br>";
            em.Message += $"Inactivated by: {user?.Name}<br><br>";
            em.Message += "CustomerId: " + location.CustomerId.ToString() + "<br>";
            em.Message += "LocationId: " + location.LocationId.ToString() + "<br>";
            em.Message += "Name: " + location.Name + "<br>";
            em.Message += "Address " + location.Address1 + ", " + location.City + ", " + location.State + " " + location.Zip + "<br><br>";
            em.Message += "Plan Year: " + location.PlanYear + "<br>";
            em.Message += "Invoice Number: " + location.InvoiceNumber + "<br>";
            em.Message += "Start Date: " + location.StartDate.GetValueOrDefault().ToShortDateString() + "<br>";
            em.Message += "End Date: " + location.EndDate.GetValueOrDefault().ToShortDateString() + "<br>";
            em.Message += "</div>";

            await emailService.SendEmailAsync(em);



            return true;
        }


        public async Task<bool> Update(int id, JsonPatchDocument patch) {

            using var _db = new DB.CPPContext(_options);

            var location = await _db.Locations.Include(x => x.LocationItems).Where(x => x.LocationId == id).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            location.NeedsExport = true;
            location.DateModifed = DateTime.Now;


            _db.Update(location);
            patch.ApplyTo(location);

            await _db.SaveChangesAsync();


            //update shipment queue with any changes
            var queueItems = await _db.ShipmentQueues.Where(x => x.LocationId == id).ToListAsync();

            if (location.Status == 0) {
                _db.RemoveRange(queueItems);
            }
            else {
                foreach (var item in queueItems) {
                    var inLocation = location.LocationItems.Where(x => x.Item == item.Item).FirstOrDefault();

                    if (inLocation != null) {
                        item.Quantity = inLocation.Quantity;
                        _db.Update(item);
                    }
                    else {
                        _db.Remove(item);
                    }
                }
            }


            await _db.SaveChangesAsync();


            return true;
        }




        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var location = await _db.Locations.Where(x => x.LocationId == id).FirstOrDefaultAsync();

            if (location == null) {
                return false;
            }

            location.DateModifed = DateTime.Now;
            location.Status = 0;
            location.IsBadAddress = false;
            _db.Update(location);


            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteFromFulfillment(List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();
            List<DB.Entities.LocationItem> locationItems = new List<DB.Entities.LocationItem>();
            List<DB.Entities.LocationInitialAddress> locationInitialAddresses = new List<DB.Entities.LocationInitialAddress>();

            foreach (var item in items) {
                var l = new Data.DB.Entities.Location() {
                    LocationId = item.Id
                };

                locations.Add(l);


                var locItems = await _db.LocationItems.Where(x => x.LocationId == item.Id).ToListAsync();

                locationItems.AddRange(locItems);


                var locAddresses = await _db.LocationInitialAddresses.Where(x => x.LocationId == item.Id).ToListAsync();

                locationInitialAddresses.AddRange(locAddresses);
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(locationItems);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(locationInitialAddresses);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(locations);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }

            return true;
        }

        public async Task<bool> DeleteReplacementFromFulfillment(List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.ReplacementOrder> locations = new List<DB.Entities.ReplacementOrder>();
            List<DB.Entities.ReplacementOrderItem> locationItems = new List<DB.Entities.ReplacementOrderItem>();

            foreach (var item in items) {
                var l = new Data.DB.Entities.ReplacementOrder() {
                    ReplacementOrderId = item.Id
                };

                locations.Add(l);

                var locItems = await _db.ReplacementOrderItems.Where(x => x.ReplacementOrderId == item.Id).ToListAsync();

                locationItems.AddRange(locItems);
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(locationItems);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(locations);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }

            return true;
        }

        public async Task<bool> IsInitialOrder(long customerId)
        {
            using var _db = new DB.CPPContext(_options);
            
            // caching for false results
            if (_initialOrders.ContainsKey(customerId))
            {
                return _initialOrders[customerId];
            }

            var order = await _db.ShippedOrders
                .Where(x => x.CustomerId == customerId)
                .OrderBy(x => x.DateProcessed)
                .FirstOrDefaultAsync();

            if (order?.DateProcessed == null || order.DateProcessed!.Value.Date == DateTime.Now.Date)
            {
                return true;
            }
            
            _initialOrders.Add(customerId, false);

            return false;
        }

        public async Task<bool> CreateFromFulfillment(List<Generic.Item> items) {
            await using var db = new DB.CPPContext(_options);

            List<DB.Entities.Location> locations = new List<DB.Entities.Location>();

            foreach (var item in items) {
                var location = await db.Locations
                    .Include(x => x.LocationItems)
                    .Include(x => x.LocationInitialAddresses)
                    .Where(x => x.LocationId == item.Id)
                    .FirstOrDefaultAsync();

                if (location != null) {
                    DB.Entities.ShippedOrder so = new() {
                        LocationId = location.LocationId,
                        CustomerId = location.CustomerId,
                        InvoiceNumber = location.InvoiceNumber,
                        Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                        Name = location.Name,
                        Attention = location.Attention,
                        Address1 = location.Address1,
                        Address2 = location.Address2,
                        City = location.City,
                        State = location.State,
                        Zip = location.Zip,
                        ShippingCarrier = location.ShippingCarrierFulfillment ?? location.ShippingCarrier,
                        Phone = location.Phone,
                        SpecialInstructions = location.SpecialInstructions,
                        DateProcessed = DateTime.Now,
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        IsImported = location.IsImported,
                        ShipmentName = "Initial Shipment",
                        NeedsExport = true,
                        OrderType = ShippedOrderType.Regular.ToInt(),
                        ShippingCost = location.ShippingCostFulfillment ?? location.ShippingCost,
                        CustomCode = location.CustomCode,
                        AddressGroupId = location.AddressGroupId,
                        PurchaseOrder = location.PurchaseOrder,
                    };

                    if ((bool)location.HasInitialAddress) {
                        var ia = location.LocationInitialAddresses.FirstOrDefault();
                        so.Name = ia.Name;
                        so.Attention = ia.Attention;
                        so.Address1 = ia.Address1;
                        so.Address2 = ia.Address2;
                        so.City = ia.City;
                        so.State = ia.State;
                        so.Zip = ia.Zip;
                    }

                    db.ShippedOrders.Add(so);

                    List<DB.Entities.ShippedOrderItem> soItems = new List<DB.Entities.ShippedOrderItem>();

                    foreach (var li in location.LocationItems) {
                        DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                            ShippedOrder = so,
                            Item = li.Item,
                            Quantity = li.Quantity,
                            Description = li.Description
                        };

                        soItems.Add(soi);
                    }

                    db.ShippedOrderItems.AddRange(soItems);

                    location.Status = 2; //active
                    location.IsImported = false;
                    location.HasInitialAddress = false;
                    location.IsOnHold = false;

                    db.Update(location);

                    await db.SaveChangesAsync();
                }
            }

            return true;
        }


        public async Task<bool> CreateReplacementFromFulfillment(List<Item> items) {
            await using var db = new DB.CPPContext(_options);

            foreach (var item in items) {

                var replacement = await db.ReplacementOrders
                    .Include(x => x.ReplacementOrderItems)
                    .Include(x => x.Customer)
                        .ThenInclude(x => x.Pricings)
                    .Where(x => x.ReplacementOrderId == item.Id)
                    .FirstOrDefaultAsync();

                if (replacement != null) {
                    DB.Entities.ShippedOrder so = new() {
                        LocationId = replacement.LocationId,
                        CustomerId = replacement.CustomerId,
                        InvoiceNumber = replacement.InvoiceNumber,
                        Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                        Name = replacement.Name,
                        Attention = replacement.Attention,
                        Address1 = replacement.Address1,
                        Address2 = replacement.Address2,
                        City = replacement.City,
                        State = replacement.State,
                        Zip = replacement.Zip,
                        ShippingCarrier = replacement.ShippingCarrier,
                        Phone = replacement.Phone,
                        SpecialInstructions = replacement.SpecialInstructions,
                        DateProcessed = DateTime.Now,
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        ShipmentName = "Replacement Order",
                        NeedsExport = true,
                        OrderType = ShippedOrderType.Replacement.ToInt(),
                        ShippingCost = replacement.ShippingCost,
                        CustomCode = replacement.CustomCode,
                        AddressGroupId = replacement.AddressGroupId,
                        PurchaseOrder = replacement.PurchaseOrder
                    };

                    db.ShippedOrders.Add(so);

                    List<DB.Entities.ShippedOrderItem> soItems = new List<DB.Entities.ShippedOrderItem>();

                    var replacementItems = replacement.ReplacementOrderItems
                        .Select(y => Items.FulfillmentItemMapper.Map(y, replacement.Customer))
                        .ToList();
                    
                    foreach (var li in replacementItems) {
                        DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                            ShippedOrder = so,
                            Item = li.Item,
                            Quantity = Convert.ToInt16(li.Quantity),
                            Description = li.Description,
                            Price = li.Price,
                        };

                        soItems.Add(soi);
                    }

                    db.ShippedOrderItems.AddRange(soItems);

                    replacement.Customer = null; // to avoid 'another instance is already being tracked'
                    replacement.IsShipped = true;
                    db.Update(replacement);

                    await db.SaveChangesAsync();
                }
            }

            return true;
        }

        public async Task<bool> CreateFulfillmentRenewalFromRenewals()
        {
            await using var db = new DB.CPPContext(_options);

            var locations = await db.Locations
                .Include(x => x.LocationItems)
                .Where(x => x.LocationType == LocationType.Physical.ToInt() && x.IsRenewal == true)
                .ToListAsync();

            foreach (var location in locations)
            {
                var items = location.LocationItems
                    .Where(x => PricingHelper.CppRegex.Match(x.Item).Success)
                    .ToList();

                if (items.Count > 0)
                {
                    await CreateFulfillmentOrder(FulfillmentOrderType.Renewal, location, items, true);
                }

                location.IsRenewal = false;
                db.Update(location);

                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> UpdateFromFulfillment(List<PatchList> items)
        {
            using var db = new DB.CPPContext(_options);

            foreach (var item in items)
            {
                var location = await db.Locations
                    .Include(x => x.LocationItems)
                    .Include(x => x.LocationInitialAddresses)
                    .Where(x => x.LocationId == item.Id)
                    .FirstOrDefaultAsync();

                if (location == null)
                {
                    return false;
                }

                if (location.HasInitialAddress == true)
                {
                    foreach (var path in item.Patch.Operations)
                    {
                        path.path = path.path switch
                        {
                            "/name" => "/locationInitialAddresses/0/name",
                            "/attention" => "/locationInitialAddresses/0/attention",
                            "/address1" => "/locationInitialAddresses/0/address1",
                            "/address2" => "/locationInitialAddresses/0/address2",
                            "/city" => "/locationInitialAddresses/0/city",
                            "/state" => "/locationInitialAddresses/0/state",
                            "/zip" => "/locationInitialAddresses/0/zip",
                            _ => path.path
                        };
                    }
                }

                location.NeedsExport = true;
                location.DateModifed = DateTime.Now;
                var previousShippingCarrier = location.ShippingCarrier;
                var previousShippingCost = location.ShippingCost;
                
                db.Update(location);
                item.Patch.ApplyTo(location);

                if (location.ShippingCarrier != previousShippingCarrier)
                {
                    location.ShippingCarrierFulfillment = location.ShippingCarrier;
                    location.ShippingCarrier = previousShippingCarrier;
                }
                if (location.ShippingCost != previousShippingCost)
                {
                    location.ShippingCostFulfillment = location.ShippingCost;
                    location.ShippingCost = previousShippingCost;
                }

                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> UpdateReplacementFromFulfillment(List<PatchList> items) {
            using var _db = new DB.CPPContext(_options);

            foreach (var item in items) {
                var location = await _db.ReplacementOrders
                    .Include(x => x.ReplacementOrderItems)
                    .Where(x => x.ReplacementOrderId == item.Id)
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

        #region Reshipments

        public async Task<List<Reshipment>> SearchReshipmentOrdersAsync(SearchRequest request = null)
        {
            var results = new List<Reshipment>();

            await using var db = new DB.CPPContext(_options);

            var query = db.Reshipments
                .Include(x => x.ReshipmentItems)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.AddressGroups)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.CustomerLogins)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .Include(x => x.Location)
                .AsQueryable();

            query = query.Where(x => x.IsShipped == false);

            if (request != null)
            {
                if (request.Query.Contains("@"))
                {
                    //search by email
                    query = query.Where(x => x.Customer.CustomerLogins.Any(x => x.Email.ToLower() == request.Query.ToLower()));
                }
                else
                {
                    query = query.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }

            var orders = await query
                .Select(c => ReshipmentMapper.Map(c))
                .AsNoTracking()
                .ToListAsync();

            results.AddRange(orders);

            return results;
        }

        public async Task<bool> DeleteReshipmentFromFulfillment(List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.Reshipment> locations = new List<DB.Entities.Reshipment>();
            List<DB.Entities.ReshipmentItem> locationItems = new List<DB.Entities.ReshipmentItem>();

            foreach (var item in items) {
                var l = new Data.DB.Entities.Reshipment() {
                    ReshipmentId = item.Id
                };

                locations.Add(l);

                var locItems = await _db.ReshipmentItems.Where(x => x.ReshipmentId == item.Id).ToListAsync();

                locationItems.AddRange(locItems);
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(locationItems);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(locations);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }

            return true;
        }



        public async Task<bool> CreateReshipmentFromFulfillment(List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            foreach (var item in items) {

                var reship = await _db.Reshipments
                                        .Include(x => x.ReshipmentItems)
                                        .Include(x => x.Location)
                                        .Include(x => x.OriginalShippedOrder)
                                        .Where(x => x.ReshipmentId == item.Id).FirstOrDefaultAsync();

                if (reship != null) {
                    DB.Entities.ShippedOrder so = new() {
                        LocationId = reship.LocationId,
                        CustomerId = reship.CustomerId,
                        InvoiceNumber = reship.OriginalShippedOrder.InvoiceNumber,
                        Status = ShippedOrderStatus.ReadyToShip.ToByte(),
                        Name = reship.Name,
                        Attention = reship.Attention,
                        Address1 = reship.Address1,
                        Address2 = reship.Address2,
                        City = reship.City,
                        State = reship.State,
                        Zip = reship.Zip,
                        ShippingCarrier = reship.ShippingCarrier,
                        Phone = reship.OriginalShippedOrder.Phone,
                        DateProcessed = DateTime.Now,
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        ShipmentName = "Reship - " + reship.OriginalShippedOrder.ShipmentName,
                        IsReship = true,
                        ShippingCost = reship.ShippingCost,
                        OriginalShippedOrderId = reship.OriginalShippedOrderId,
                        NeedsExport = true,
                        SpecialInstructions = reship.SpecialInstructions,
                        OrderType = ShippedOrderType.Reship.ToInt(),
                        CustomCode = reship.CustomCode,
                        AddressGroupId = reship.AddressGroupId,
                        PurchaseOrder = reship.PurchaseOrder
                    };

                    _db.ShippedOrders.Add(so);

                    List<DB.Entities.ShippedOrderItem> soItems = new List<DB.Entities.ShippedOrderItem>();

                    foreach (var li in reship.ReshipmentItems) {
                        DB.Entities.ShippedOrderItem soi = new DB.Entities.ShippedOrderItem() {
                            ShippedOrder = so,
                            Item = li.Item,
                            Quantity = Convert.ToInt16(li.Quantity),
                            Description = li.Description
                        };

                        soItems.Add(soi);
                    }

                    _db.ShippedOrderItems.AddRange(soItems);

                    reship.IsShipped = true;
                    _db.Update(reship);

                    await _db.SaveChangesAsync();
                }
            }

            return true;
        }


        public async Task<bool> UpdateReshipmentFromFulfillment(List<PatchList> items) {
            using var _db = new DB.CPPContext(_options);

            foreach (var item in items) {
                var location = await _db.Reshipments.Where(x => x.ReshipmentId == item.Id).FirstOrDefaultAsync();

                if (location == null) {
                    return false;
                }

                _db.Update(location);
                item.Patch.ApplyTo(location);

                await _db.SaveChangesAsync();

            }

            return true;
        }


        public async Task<bool> CreateReshipmentFromAdmin(ReshipmentRequest request) {
            using var _db = new DB.CPPContext(_options);

            var originalOrder = await _db.ShippedOrders
                                        .Include(x => x.ShippedOrderItems)
                                        .Where(x => x.ShippedOrderId == request.ShippedOrderId)
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync();

            if (originalOrder == null) {
                return false;
            }

            return await CreateReshipmentRecord(originalOrder, request);
        }

        public async Task<bool> BulkCreateReshipmentFromAdmin(BulkReshipmentRequest request)
        {
            await using DB.CPPContext db = new(_options);

            var originalOrders = await db.ShippedOrders
                .Include(o => o.ShippedOrderItems)
                .Where(o => request.ShippedOrderIds.Any(id => id == o.ShippedOrderId))
                .ToListAsync();

            foreach (DB.Entities.ShippedOrder originalOrder in originalOrders)
            {
                var location = await db.Locations
                    .Where(l => l.LocationId == originalOrder.LocationId)
                    .FirstOrDefaultAsync();
                if (location == null)
                {
                    continue;
                }

                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                DB.Entities.Reshipment reshipment = new()
                {
                    LocationId = location.LocationId,
                    CustomerId = location.CustomerId,
                    Name = location.Name,
                    Attention = location.Attention,
                    Address1 = location.Address1,
                    Address2 = location.Address2,
                    City = location.City,
                    State = location.State,
                    Zip = location.Zip,
                    ShippingCarrier = location.ShippingCarrier,
                    ShippingCost = request.ShippingCharge,
                    OriginalShippedOrderId = originalOrder.ShippedOrderId,
                    RequestDate = DateTime.Now,
                    IsShipped = false,
                    SpecialInstructions = request.SpecialInstructions,
                    CustomCode = location.CustomCode,
                    AddressGroupId = location.AddressGroupId,
                    PurchaseOrder = location.PurchaseOrder,
                };

                db.Add(reshipment);
                await db.SaveChangesAsync();

                List<DB.Entities.ReshipmentItem> newItems = new();
                foreach (var item in originalOrder.ShippedOrderItems)
                {
                    DB.Entities.ReshipmentItem roi = new()
                    {
                        ReshipmentId = reshipment.ReshipmentId,
                        Item = item.Item,
                        Description = item.Description,
                        Quantity = item.Quantity
                    };
                    newItems.Add(roi);
                }

                db.AddRange(newItems);
                await db.SaveChangesAsync();

                if (!originalOrder.TrackingStatus.HasValue)
                {
                    originalOrder.TrackingStatus = TrackingStatus.ReshipmentCreated.ToInt();

                    db.Update(originalOrder);
                    await db.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }

            return true;
        }

        public async Task<bool> CreateReshipmentRecord(DB.Entities.ShippedOrder originalOrder, ReshipmentRequest request)
        {
            await using var db = new DB.CPPContext(_options);

            var loc = await db.Locations
                .Where(x => x.LocationId == originalOrder.LocationId)
                .FirstOrDefaultAsync();
            if (loc == null)
            {
                return false;
            }

            var updateLocation = false;

            if (request.UpdateLocationAddress)
            {
                loc.Name = request.Name;
                loc.Address1 = request.Address1;
                loc.Address2 = request.Address2;
                loc.City = request.City;
                loc.State = request.State;
                loc.Zip = request.Zip;
                updateLocation = true;
            }

            await using var transaction = await db.Database.BeginTransactionAsync();

            if (updateLocation)
            {
                db.Update(loc);
                await db.SaveChangesAsync();
            }

            if (request.Items.Count > 0)
            {
                var reshipment = new DB.Entities.Reshipment
                {
                    LocationId = loc.LocationId,
                    CustomerId = loc.CustomerId,
                    Name = request.Name,
                    Attention = request.Attention,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    City = request.City,
                    State = request.State,
                    Zip = request.Zip,
                    ShippingCarrier = request.ShippingCarrier,
                    ShippingCost = request.ShippingCharge,
                    OriginalShippedOrderId = request.ShippedOrderId,
                    RequestDate = DateTime.Now,
                    IsShipped = false,
                    SpecialInstructions = request.SpecialInstructions,
                    CustomCode = loc.CustomCode,
                    AddressGroupId = loc.AddressGroupId,
                    PurchaseOrder = loc.PurchaseOrder,
                };

                db.Add(reshipment);
                await db.SaveChangesAsync();

                var newItems = new List<DB.Entities.ReshipmentItem>();
                foreach (var item in request.Items)
                {
                    var i = originalOrder.ShippedOrderItems.FirstOrDefault(x => x.ShippedOrderItemId == item.ItemId);
                    if (i != null)
                    {
                        DB.Entities.ReshipmentItem roi = new()
                        {
                            ReshipmentId = reshipment.ReshipmentId,
                            Item = i.Item,
                            Description = i.Description,
                            Quantity = item.Quantity
                        };
                        newItems.Add(roi);
                    }
                }

                db.AddRange(newItems);
                await db.SaveChangesAsync();

                if (!originalOrder.TrackingStatus.HasValue)
                {
                    originalOrder.TrackingStatus = TrackingStatus.ReshipmentCreated.ToInt();

                    db.Update(originalOrder);
                    await db.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }

            return true;
        }

        #endregion

        #region eCompliance

        public async Task<bool> CreateEComplianceOrderFromAdmin(long customerId, bool renewal)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.Customer customer = await db.Customers
                .Include(c => c.Locations.Where(l => l.LocationType == LocationType.eCompliance.ToInt()))
                    .ThenInclude(l => l.LocationItems)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            DB.Entities.Location eComplianceLocation = customer?.Locations.FirstOrDefault();
            if (eComplianceLocation == null)
            {
                return false;
            }

            var currentItems = eComplianceLocation.LocationItems.ToList();
            List<DB.Entities.LocationItem> requestedItems =
                await CollectEComplianceItems(db, customer, eComplianceLocation);

            List<DB.Entities.LocationItem> itemsToAdd =
                await SyncEComplianceItems(db, currentItems, requestedItems);
            if (renewal)
            {
                itemsToAdd = requestedItems;
            }

            return await CreateFulfillmentOrder(FulfillmentOrderType.eCompliance, eComplianceLocation, itemsToAdd, renewal);
        }

        public async Task<bool> UpdateEComplianceByCustomer(long customerId, JsonPatchDocument patch = null)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.Customer customer = await db.Customers
                .Include(c => c.Locations.Where(l => l.LocationType == LocationType.eCompliance.ToInt()))
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            if (customer == null)
            {
                return false;
            }

            DB.Entities.Location eComplianceLocation =
                customer.Locations.FirstOrDefault() ?? await AddEComplianceLocation(db, customer);

            if (patch is { Operations.Count: > 0 })
            {
                db.Update(eComplianceLocation);
                patch.ApplyTo(eComplianceLocation);

                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> SyncEComplianceItems(long customerId)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.Customer customer = await db.Customers
                .Include(c => c.Locations.Where(l => l.LocationType == LocationType.eCompliance.ToInt()))
                .ThenInclude(l => l.LocationItems)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            DB.Entities.Location eComplianceLocation = customer?.Locations.FirstOrDefault();
            if (eComplianceLocation == null)
            {
                return false;
            }

            var currentItems = eComplianceLocation.LocationItems.ToList();
            List<DB.Entities.LocationItem> requestedItems =
                await CollectEComplianceItems(db, customer, eComplianceLocation);

            _ = await SyncEComplianceItems(db, currentItems, requestedItems);

            return true;
        }

        public async Task InitEComplianceLocations()
        {
            await using DB.CPPContext db = new(_options);

            var eComplianceCustomers = await db.Customers
                .Include(c => c.Locations.Where(l => l.LocationType == LocationType.eCompliance.ToInt()))
                .Where(c => !string.IsNullOrEmpty(c.TelecommuteStates) ||
                            !string.IsNullOrEmpty(c.TelecommuteStatesSpanish) ||
                            !string.IsNullOrEmpty(c.TelecommuteProvinces) ||
                            !string.IsNullOrEmpty(c.TelecommuteProvincesFrench))
                .ToListAsync();

            foreach (DB.Entities.Customer eComplianceCustomer in eComplianceCustomers)
            {
                if (eComplianceCustomer.Locations.Count > 0)
                {
                    continue;
                }

                await AddEComplianceLocation(db, eComplianceCustomer);
            }
        }

        private static async Task<DB.Entities.Location> AddEComplianceLocation(
            DB.CPPContext db,
            DB.Entities.Customer customer)
        {
            await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

            DB.Entities.Location eComplianceLocation = new()
            {
                CustomerId = customer.CustomerId,
                DateCreated = DateTime.Now,
                DateModifed = DateTime.Now,
                Status = LocationStatus.Active.ToByte(),
                LocationType = LocationType.eCompliance.ToInt()
            };

            db.Add(eComplianceLocation);
            await db.SaveChangesAsync();

            List<DB.Entities.LocationItem> locationItems =
                await CollectEComplianceItems(db, customer, eComplianceLocation);
            db.AddRange(locationItems);

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return eComplianceLocation;
        }

        private static async Task<List<DB.Entities.LocationItem>> SyncEComplianceItems(
            DB.CPPContext db,
            List<DB.Entities.LocationItem> currentItems,
            List<DB.Entities.LocationItem> requestedItems)
        {
            List<DB.Entities.LocationItem> itemsToAdd = new();

            await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

            // find redundant items
            foreach (DB.Entities.LocationItem currentItem in currentItems)
            {
                DB.Entities.LocationItem requestedItem = requestedItems.FirstOrDefault(i =>
                    string.Equals(i.Item, currentItem.Item, StringComparison.OrdinalIgnoreCase));
                if (requestedItem == null)
                {
                    db.Remove(currentItem);
                }
            }

            // add new items
            foreach (DB.Entities.LocationItem requestedItem in requestedItems)
            {
                DB.Entities.LocationItem currentItem = currentItems.FirstOrDefault(i =>
                    string.Equals(i.Item, requestedItem.Item, StringComparison.OrdinalIgnoreCase));
                if (currentItem == null)
                {
                    itemsToAdd.Add(requestedItem);

                    db.Add(requestedItem);
                }
            }

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return itemsToAdd;
        }

        private static async Task<List<DB.Entities.LocationItem>> CollectEComplianceItems(
            DB.CPPContext db,
            DB.Entities.Customer customer,
            DB.Entities.Location eComplianceLocation)
        {
            var items = await db.Items.ToListAsync();

            List<DB.Entities.LocationItem> eComplianceItems = new();

            if (!string.IsNullOrWhiteSpace(customer.TelecommuteStates))
            {
                string[] states =
                    customer.TelecommuteStates.Split(TelecommuteItemsSeparator, StringSplitOptions.RemoveEmptyEntries);
                bool singleState = states.Length == 1;
                foreach (string state in states)
                {
                    string name = $"eCompliance-{state}50";
                    string description = name;

                    if (singleState && string.Equals(state, "ALLUSEN", StringComparison.OrdinalIgnoreCase))
                    {
                        name = "TCPKG1";
                        description = "eCompliance - All States - English";
                    }

                    eComplianceItems.Add(CreateEComplianceItem(eComplianceLocation.LocationId, name, description, items));
                }
            }

            if (!string.IsNullOrWhiteSpace(customer.TelecommuteStatesSpanish))
            {
                string[] states =
                    customer.TelecommuteStatesSpanish.Split(TelecommuteItemsSeparator, StringSplitOptions.RemoveEmptyEntries);
                bool singleState = states.Length == 1;
                foreach (string state in states)
                {
                    string name = $"eCompliance-{state}50SP";
                    string description = name;

                    if (singleState && string.Equals(state, "ALLUS", StringComparison.OrdinalIgnoreCase))
                    {
                        name = "TCPKG1SP";
                        description = "eCompliance - All States - Spanish";
                    }

                    eComplianceItems.Add(CreateEComplianceItem(eComplianceLocation.LocationId, name, description, items));
                }
            }

            if (!string.IsNullOrWhiteSpace(customer.TelecommuteProvinces))
            {
                string[] provinces =
                    customer.TelecommuteProvinces.Split(TelecommuteItemsSeparator, StringSplitOptions.RemoveEmptyEntries);
                bool singleProvince = provinces.Length == 1;
                foreach (string province in provinces)
                {
                    string name = $"eCompliance-{province}80";
                    string description = $"{province} Labor Law Poster";

                    if (singleProvince && string.Equals(province, "ALLCAEN", StringComparison.OrdinalIgnoreCase))
                    {
                        name = "TCPKG1CAN";
                        description = "eCompliance - All Provinces - English";
                    }

                    eComplianceItems.Add(CreateEComplianceItem(eComplianceLocation.LocationId, name, description, items));
                }
            }

            if (!string.IsNullOrWhiteSpace(customer.TelecommuteProvincesFrench))
            {
                string[] provinces =
                    customer.TelecommuteProvincesFrench.Split(TelecommuteItemsSeparator, StringSplitOptions.RemoveEmptyEntries);
                foreach (string province in provinces)
                {
                    string name = $"eCompliance-{province}80FR";
                    string description = $"{province} Labor Law Poster - French";

                    eComplianceItems.Add(CreateEComplianceItem(eComplianceLocation.LocationId, name, description, items));
                }
            }

            return eComplianceItems;
        }

        private static DB.Entities.LocationItem CreateEComplianceItem(
            long locationId,
            string name,
            string description,
            List<DB.Entities.Item> items)
        {
            DB.Entities.Item item = items.FirstOrDefault(i => i.Name == name);

            DB.Entities.LocationItem locationItem = new()
            {
                LocationId = locationId,
                Item = name,
                Quantity = 1,
                Description = item?.Description ?? description
            };

            return locationItem;
        }

        #endregion

        #region Fulfillment orders

        public async Task<List<FulfillmentOrder>> SearchFulfillmentOrdersAsync(
            bool? renewal = null,
            FulfillmentOrderType? type = null,
            SearchRequest request = null,
            string orderIds = null)
        {
            var results = new List<FulfillmentOrder>();

            await using DB.CPPContext db = new(_options);

            var query = db.FulfillmentOrders
                .Include(o => o.FulfillmentOrderItems)
                .Include(o => o.Location)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.AddressGroups)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.CustomerLogins)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .Include(x => x.AddressGroup)
                .AsQueryable();

            query = query.Where(o => !o.IsProcessed);

            if (renewal.HasValue)
            {
                query = query.Where(o => o.IsRenewal == renewal.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(o => o.FulfillmentOrderType == type.Value.ToInt());
            }

            if (request != null)
            {
                if (request.Query.Contains("@"))
                {
                    query = query.Where(o => o.Customer.CustomerLogins.Any(l => l.Email.ToLower() == request.Query.ToLower()));
                }
                else if (int.TryParse(request.Query, out _))
                {
                    query = query.Where(o => o.InvoiceNumber == request.Query);
                }
                else
                {
                    query = query.Where(o => EF.Functions.Like(o.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                }
            }

            if (!string.IsNullOrWhiteSpace(orderIds))
            {
                List<long> ids = new();

                foreach (string s in orderIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (long.TryParse(s, out long id))
                    {
                        ids.Add(id);
                    }
                }

                if (ids.Count > 0)
                {
                    query = query.Where(x => ids.Any(id => id == x.FulfillmentOrderId));
                }
            }

            var orders = await query
                .Select(o => FulfillmentOrderMapper.Map(o))
                .ToListAsync();

            foreach (var x in orders)
            {
                x.Items = x.InternalItems
                    .Select(y => Items.FulfillmentItemMapper.Map(y, x.Customer))
                    .ToList();
            }

            results.AddRange(orders);

            return results;
        }

        public async Task<bool> CreateFulfillmentOrderFromFulfillment(List<Item> items)
        {
            await using DB.CPPContext db = new(_options);

            foreach (Item item in items)
            {
                DB.Entities.FulfillmentOrder fulfillmentOrder = await db.FulfillmentOrders
                    .Include(o => o.FulfillmentOrderItems)
                    .FirstOrDefaultAsync(o => o.FulfillmentOrderId == item.Id);
                if (fulfillmentOrder == null)
                {
                    continue;
                }

                bool isInitial = await IsInitialOrder(fulfillmentOrder.CustomerId);

                FulfillmentOrderType type = fulfillmentOrder.FulfillmentOrderType.ToFulfillmentOrderTypeEnum();
                string shipmentName = type switch
                {
                    FulfillmentOrderType.eCompliance => "eCompliance Order",
                    FulfillmentOrderType.Renewal => "Renewal Order",
                    FulfillmentOrderType.BillOnly => "Bill-only Order",
                    _ => throw new NotImplementedException()
                };
                ShippedOrderType shippedOrderType = type switch
                {
                    FulfillmentOrderType.eCompliance => ShippedOrderType.ECompliance,
                    FulfillmentOrderType.Renewal => ShippedOrderType.Renewal,
                    FulfillmentOrderType.BillOnly => ShippedOrderType.BillOnly,
                    _ => throw new NotImplementedException()
                };

                DB.Entities.ShippedOrder shippedOrder = new()
                {
                    LocationId = fulfillmentOrder.LocationId,
                    CustomerId = fulfillmentOrder.CustomerId,
                    InvoiceNumber = fulfillmentOrder.InvoiceNumber,
                    Status = ShippedOrderStatus.Shipped.ToByte(),
                    Name = fulfillmentOrder.Name,
                    Attention = fulfillmentOrder.Attention,
                    Address1 = fulfillmentOrder.Address1,
                    Address2 = fulfillmentOrder.Address2,
                    City = fulfillmentOrder.City,
                    State = fulfillmentOrder.State,
                    Zip = fulfillmentOrder.Zip,
                    Phone = fulfillmentOrder.Phone,
                    SpecialInstructions = fulfillmentOrder.SpecialInstructions,
                    ShippingCarrier = fulfillmentOrder.ShippingCarrier,
                    DateProcessed = DateTime.Now,
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    ShipmentName = shipmentName,
                    NeedsExport = true,
                    OrderType = shippedOrderType.ToInt(),
                    IsInitial = isInitial,
                    IsRenewal = fulfillmentOrder.IsRenewal,
                    ShippingCost = fulfillmentOrder.ShippingCost,
                    CustomCode = fulfillmentOrder.CustomCode,
                    AddressGroupId = fulfillmentOrder.AddressGroupId,
                    PurchaseOrder = fulfillmentOrder.PurchaseOrder
                };

                var shippedOrderItems = fulfillmentOrder.FulfillmentOrderItems
                    .Select(i => new DB.Entities.ShippedOrderItem
                    {
                        ShippedOrder = shippedOrder,
                        Item = i.Item,
                        Quantity = Convert.ToInt16(i.Quantity),
                        Description = i.Description
                    })
                    .ToList();

                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                db.ShippedOrders.Add(shippedOrder);
                db.ShippedOrderItems.AddRange(shippedOrderItems);

                fulfillmentOrder.IsProcessed = true;
                fulfillmentOrder.ProcessedDate = DateTime.Now;
                db.Update(fulfillmentOrder);

                await db.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            return true;
        }

        public async Task<bool> UpdateFulfillmentOrderFromFulfillment(List<PatchList> items)
        {
            await using DB.CPPContext db = new(_options);

            List<DB.Entities.FulfillmentOrder> updates = new();

            foreach (PatchList item in items)
            {
                DB.Entities.FulfillmentOrder order =
                    await db.FulfillmentOrders.FirstOrDefaultAsync(o => o.FulfillmentOrderId == item.Id);
                if (order == null)
                {
                    continue;
                }

                item.Patch.ApplyTo(order);

                updates.Add(order);
            }

            db.UpdateRange(updates);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteFulfillmentOrderFromFulfillment(List<Item> items)
        {
            await using DB.CPPContext db = new(_options);

            var orders = items
                .Select(i => new DB.Entities.FulfillmentOrder
                {
                    FulfillmentOrderId = i.Id
                })
                .ToList();

            db.RemoveRange(orders);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CreateFulfillmentOrderFromAdmin(long id)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.Location location = await db.Locations
                .Include(l => l.LocationItems)
                .FirstOrDefaultAsync(l => l.LocationId == id);
            if (location == null)
            {
                return false;
            }

            var items = location.LocationItems
                .Where(i => PricingHelper.CppRegex.Match(i.Item).Success)
                .ToList();

            return await CreateFulfillmentOrder(FulfillmentOrderType.Renewal, location, items, true);
        }

        public async Task<bool> CreateFulfillmentOrder(
            FulfillmentOrderType type,
            DB.Entities.Location location,
            List<DB.Entities.LocationItem> items,
            bool renewal = false)
        {
            await using DB.CPPContext db = new(_options);

            if (items.Count > 0)
            {
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                DB.Entities.FulfillmentOrder order = new()
                {
                    LocationId = location.LocationId,
                    CustomerId = location.CustomerId,
                    FulfillmentOrderType = type.ToInt(),
                    RequestDate = DateTime.Now,
                    InvoiceNumber = location.InvoiceNumber,
                    Name = location.Name,
                    Attention = location.Attention,
                    Address1 = location.Address1,
                    Address2 = location.Address2,
                    City = location.City,
                    State = location.State,
                    Zip = location.Zip,
                    ShippingCarrier = location.ShippingCarrier,
                    Phone = location.Phone,
                    SpecialInstructions = location.SpecialInstructions,
                    CustomCode = location.CustomCode,
                    AddressGroupId = location.AddressGroupId,
                    PurchaseOrder = location.PurchaseOrder,
                    ShippingCost = location.ShippingCost,
                    IsRenewal = renewal
                };

                db.Add(order);
                await db.SaveChangesAsync();

                List<DB.Entities.FulfillmentOrderItem> orderItems = new();
                foreach (DB.Entities.LocationItem item in items)
                {
                    DB.Entities.FulfillmentOrderItem orderItem = new()
                    {
                        FulfillmentOrderId = order.FulfillmentOrderId,
                        Item = item.Item,
                        Description = item.Description,
                        Quantity = item.Quantity 
                    };
                    orderItems.Add(orderItem);
                }

                db.AddRange(orderItems);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            return true;
        }

        #endregion
    }
}
