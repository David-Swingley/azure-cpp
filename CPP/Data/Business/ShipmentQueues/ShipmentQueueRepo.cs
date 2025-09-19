using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CPP.Data.Business.ShippedOrders;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.Data.Business.ShipmentQueues {
    public class ShipmentQueueRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public ShipmentQueueRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }


        public async Task<List<ShipmentQueueItem>> ListAsync(string exclude = "") {
            using var _db = new DB.CPPContext(_options);

            var query =  _db.ShipmentQueues
                                .Include(x => x.Location)
                                    .ThenInclude(x => x.Customer)
                                        //.ThenInclude(x => x.CustomerLogins)
                                .Include(x => x.Shipment)
                                .AsQueryable();

            var excludeList = new string[0];
            if (!string.IsNullOrWhiteSpace(exclude)) {
                excludeList = exclude.Split(' ');

                if(excludeList.Length > 0) {
                    query = query.Include(x => x.Location).ThenInclude(x => x.LocationItems);
                }
            }

            if (excludeList.Length > 0) {
                var list = await query.Select(r => new ShipmentQueueItem {
                    ShipmentQueueId = r.ShipmentQueueId,
                    ShipmentId = r.ShipmentId,
                    ShipmentName = r.Shipment.Name,
                    CustomerName = r.Location.Customer.Name,
                    LocationId = r.LocationId,
                    LocationEndDate = r.Location.EndDate,
                    Status = r.Location.Status,
                    Name = r.Location.Name,
                    Attention = r.Location.Attention,
                    Address1 = r.Location.Address1,
                    City = r.Location.City,
                    State = r.Location.State,
                    Zip = r.Location.Zip,
                    Invoice = r.Location.InvoiceNumber,
                    IsVerified = r.IsVerified,
                    IsOnHold = (bool)r.Location.IsOnHold,
                    Item = r.Item,
                    Quantity = Convert.ToInt16(r.Quantity),
                    Description = r.Description,
                    ComplianceCode = r.Shipment.ComplianceCode,
                    //Email = r.Location.Customer.CustomerLogins.Where(x => x.LoginType == 1).FirstOrDefault().Email,
                    Items = r.Location.LocationItems.Select(x => x.Item.ToUpper()).ToList()
                }).AsNoTracking().ToListAsync();


                foreach (var q in list) {
                    if (q.LocationEndDate < DateTime.Now) {
                        q.IsExpired = true;
                    }
                }

                var filteredList = new List<ShipmentQueueItem>();

                foreach(var shipment in list) {
                    var found = false;
                    foreach (var item in excludeList) {
                        if (shipment.Items.Contains(item.ToUpper())) {
                            found = true;
                            break;
                        }
                    }
                    if (!found) {
                        filteredList.Add(shipment);
                    }
                }


                return filteredList;
            }
            else {
                var list = await query.Select(r => new ShipmentQueueItem {
                                                        ShipmentQueueId = r.ShipmentQueueId,
                                                        ShipmentId = r.ShipmentId,
                                                        ShipmentName = r.Shipment.Name,
                                                        CustomerName = r.Location.Customer.Name,
                                                        LocationId = r.LocationId,
                                                        LocationEndDate = r.Location.EndDate,
                                                        Status = r.Location.Status,
                                                        Name = r.Location.Name,
                                                        Attention = r.Location.Attention,
                                                        Address1 = r.Location.Address1,
                                                        City = r.Location.City,
                                                        State = r.Location.State,
                                                        Zip = r.Location.Zip,
                                                        Invoice = r.Location.InvoiceNumber,
                                                        IsVerified = r.IsVerified,
                                                        IsOnHold = (bool)r.Location.IsOnHold,
                                                        Item = r.Item,
                                                        Quantity = Convert.ToInt16(r.Quantity),
                                                        Description = r.Description,
                                                        ComplianceCode = r.Shipment.ComplianceCode,
                                                        //Email = r.Location.Customer.CustomerLogins.Where(x => x.LoginType == 1).FirstOrDefault().Email
                                                    }).AsNoTracking().ToListAsync();


                foreach (var q in list) {
                    if (q.LocationEndDate < DateTime.Now) {
                        q.IsExpired = true;
                    }
                }

                return list;
            }
        }


        public async Task<bool> MoveToQueue(int shipmentId) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Shipments
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.ShipmentId == shipmentId);

            var s = await cQuery.FirstOrDefaultAsync();

            if (s == null)
                return false;

            List<int> groups = new List<int>();
            List<long> items = new List<long>();

            if (!string.IsNullOrWhiteSpace(s.ItemGroupIDs))
                groups = s.ItemGroupIDs.Split("|").Select(Int32.Parse).ToList();

            if (!string.IsNullOrWhiteSpace(s.ItemIDs))
                items = s.ItemIDs.Split("|").Select(Int64.Parse).ToList();

            if (groups.Count > 0) {
                foreach (var g in groups) {
                    var groupItems = await _db.ItemGroupMappings.Where(x => x.ItemGroupId == g).ToListAsync();

                    foreach (var gi in groupItems) {
                        if (!items.Contains(gi.ItemId)) {
                            items.Add(gi.ItemId);
                        }
                    }
                }
            }

            if (items.Count > 0) {
                foreach (var i in items) {

                    var code = await _db.Items.Where(x => x.ItemId == i && x.Active == true).FirstOrDefaultAsync();

                    if (code != null) {
                        var orders = await _db.LocationItems
                                                .Include(x => x.Location)
                                                .Where(x => x.Item == code.Name && x.Location.Status == 2)
                                                .Select(x => new DB.Entities.ShipmentQueue {
                                                    LocationId = x.LocationId,
                                                    ShipmentId = shipmentId,
                                                    IsVerified = false,
                                                    Item = x.Item,
                                                    Quantity = x.Quantity,
                                                    Description = x.Description
                                                }).ToListAsync();



                        _db.ShipmentQueues.AddRange(orders);
                        await _db.SaveChangesAsync();
                    }
                }
            }


            s.LastRunDate = DateTime.Now;
            _db.Update(s);
            await _db.SaveChangesAsync();

            return true;
        }



        public async Task<bool> DeleteFromQueue(List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            List<DB.Entities.ShipmentQueue> queueItems = new List<DB.Entities.ShipmentQueue>();
            foreach(var i in items) {
                var sq = new Data.DB.Entities.ShipmentQueue() {
                    ShipmentQueueId = i.Id
                };

                queueItems.Add(sq);
            }

            _db.RemoveRange(queueItems);
            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> CreateFromQueue(List<ShipmentQueueItem> items) {
            using var _db = new DB.CPPContext(_options);

            var groupDict = new Dictionary<long, List<ShipmentQueueItem>>();

            foreach (var i in items) {
                long locationId = i.LocationId;

                if (groupDict.ContainsKey(locationId)) {
                    var list = groupDict[locationId];
                    list.Add(i);
                }
                else {
                    var list = new List<ShipmentQueueItem> {
                        i
                    };

                    groupDict.Add(locationId, list);
                }
            }

            foreach (var id in groupDict.Keys) {
                var queuedItems = groupDict[id];
                var queuedItemsToDelete = new List<DB.Entities.ShipmentQueue>();

                var shipmentNames = new List<string>();
                foreach (var qid in queuedItems) {
                    if (!shipmentNames.Contains(qid.ShipmentName)) {
                        shipmentNames.Add(qid.ShipmentName);
                    }

                    var sq = new DB.Entities.ShipmentQueue() {
                        ShipmentQueueId = qid.ShipmentQueueId
                    };
                    queuedItemsToDelete.Add(sq);
                }

                var location = await _db.Locations.Where(x => x.LocationId == id && x.IsOnHold != true).FirstOrDefaultAsync();

                if(location != null) {
                    var locationNames = string.Join(" | ", shipmentNames);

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
                        Phone = location.Phone,
                        DateProcessed = DateTime.Now,
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        ShipmentName = locationNames?[0..Math.Min(locationNames.Length, 255)],
                        NeedsExport = true,
                        ComplianceCode = queuedItems.FirstOrDefault().ComplianceCode,
                        OrderType = ShippedOrderType.Revision.ToInt(),
                    };

                    _db.ShippedOrders.Add(so);

                    var soItems = new List<DB.Entities.ShippedOrderItem>();

                    foreach (var qid in queuedItems) {
                        var soi = new DB.Entities.ShippedOrderItem() {
                            ShippedOrder = so,
                            Item = qid.Item,
                            Quantity = qid.Quantity,
                            Description = qid.Description
                        };

                        soItems.Add(soi);
                    }

                    _db.ShippedOrderItems.AddRange(soItems);

                    _db.RemoveRange(queuedItemsToDelete);

                    await _db.SaveChangesAsync();
                }
            }

            return true;
        }



        public async Task<bool> VerifyFromCustomer(long customerId, List<Generic.Item> items) {
            using var _db = new DB.CPPContext(_options);

            foreach (var l in items) {
                var sqs = await _db.ShipmentQueues.Where(x => x.LocationId == l.Id).ToListAsync();

                if (sqs != null && sqs.Count > 0) {

                    foreach (var sq in sqs) {
                        sq.IsVerified = true;
                        _db.Update(sq);
                    }
                }
            }

            await _db.SaveChangesAsync();

            return true;
        }


    }
}
