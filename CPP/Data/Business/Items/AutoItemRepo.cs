using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Uploads;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Items
{
    public class AutoItemRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public AutoItemRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<AutoItem>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.AutoItems
                            .Include(x => x.Customer)
                            .Include(x => x.AutoItemMappings)
                            .Include(x => x.AutoItemZips)
                            .Select(x => new AutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                CustomerId = x.CustomerId,
                                CustomerName = x.Customer.Name,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.AutoItemMappings.Count(),
                                ZipCount = x.AutoItemZips.Count()
                            }).OrderBy(x => x.Name).ToListAsync();

            //var mappings = await _db.AutoItemMappings
            //                        .GroupBy(x => x.AutoItemId)
            //                        .Select(g => new {
            //                            GroupId = g.Key,
            //                            Count = g.Count()

            //                        })
            //                        .ToListAsync();

            //foreach(var i in list) {
            //    var g = mappings.Where(x => x.GroupId == i.AutoItemId).FirstOrDefault();

            //    if (g != null)
            //        i.ItemCount = g.Count; 
            //}

            return list;
        }



        public async Task<List<AutoItem>> SearchAsync(Generic.SearchRequest request) {

            List<Items.AutoItem> results = new List<Items.AutoItem>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var items = await _db.AutoItems
                            .Include(x => x.AutoItemMappings)
                            .Include(x => x.AutoItemZips)
                            .Select(x => new AutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                CustomerId = x.CustomerId,
                                CustomerName = x.Customer.Name,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.AutoItemMappings.Count(),
                                ZipCount = x.AutoItemZips.Count()
                            })
                            .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"))
                            .OrderBy(x => x.Name).ToListAsync();
                results.AddRange(items);


                //search description
                items = await _db.AutoItems
                            .Include(x => x.AutoItemMappings)
                            .Include(x => x.AutoItemZips)
                            .Select(x => new AutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                CustomerId = x.CustomerId,
                                CustomerName = x.Customer.Name,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.AutoItemMappings.Count(),
                                ZipCount = x.AutoItemZips.Count()
                            })
                            .Where(x => EF.Functions.Like(x.Description, "%" + request.Query.Replace(" ", "%") + "%"))
                            .OrderBy(x => x.Name).ToListAsync();
                results.AddRange(items);

                results = results
                              .GroupBy(p => p.AutoItemId)
                              .Select(g => g.First())
                              .OrderBy(x => x.Name)
                              .ToList();
            }

            return results;
        }


        public async Task<AutoItem> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.AutoItems.Include(x => x.AutoItemZips).Include(x => x.AutoItemMappings).ThenInclude(x => x.Item).Include(x => x.Customer).Where(x => x.AutoItemId == id).Select(x => new AutoItem {
                AutoItemId = x.AutoItemId,
                Name = x.Name,
                CustomerId = x.CustomerId,
                CustomerName = x.Customer.Name,
                State = x.State,
                Description = x.Description,
                Active = x.Active,
                ZipCodes = x.AutoItemZips,
                Items = x.AutoItemMappings
            }).FirstOrDefaultAsync();


            item.ZipCodeString = String.Join(", ", item.ZipCodes.Select(x => x.Zip));

            return item;

        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.AutoItems.Include(x => x.AutoItemZips).Include(x => x.AutoItemMappings).Where(x => x.AutoItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(item.AutoItemZips);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(item.AutoItemMappings);
                    await _db.SaveChangesAsync();

                    _db.Remove(item);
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

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var item = await _db.AutoItems.Include(x => x.AutoItemZips).Include(x => x.AutoItemMappings).Where(x => x.AutoItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            #region Zip code update
            Microsoft.AspNetCore.JsonPatch.Operations.Operation zipOperation = null;

            foreach (var op in patch.Operations) {
                if (op.path == "/zipCodeString") {
                    zipOperation = op;
                }
                break;
            }

            if (zipOperation != null) {
                if (item.AutoItemZips != null) {  //remove all current zip codes
                    for (var i = item.AutoItemZips.Count - 1; i >= 0; i--) {
                        Microsoft.AspNetCore.JsonPatch.Operations.Operation op = new Microsoft.AspNetCore.JsonPatch.Operations.Operation {
                            op = "remove",
                            path = "/autoItemZips/" + i
                        };

                        patch.Operations.Add(op);
                    }
                }

                //get zip string and remove current operation
                var zips = zipOperation.value.ToString().Replace(" ", "").Split(",").ToList();
                patch.Operations.Remove(zipOperation);

                //add new zips to operation
                foreach (string s in zips) {
                    if (s.Length != 5 || !Int32.TryParse(s, out _)) {
                        continue;
                    }

                    Microsoft.AspNetCore.JsonPatch.Operations.Operation op = new Microsoft.AspNetCore.JsonPatch.Operations.Operation {
                        op = "add",
                        path = "/autoItemZips/-"
                    };

                    dynamic zipCodeObject = new ExpandoObject();
                    zipCodeObject.AutoItemId = item.AutoItemId;
                    zipCodeObject.Zip = s;

                    op.value = zipCodeObject;

                    patch.Operations.Add(op);
                }
            }
            #endregion

            _db.Update(item);
            patch.ApplyTo(item);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<AutoItem> Add(AutoItem autoItem) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.AutoItem i = new DB.Entities.AutoItem {
                Name = autoItem.Name,
                Description = autoItem.Description,
                CustomerId = autoItem.CustomerId,
                State = autoItem.State,
                AutoItemZips = autoItem.ZipCodes,
                AutoItemMappings = autoItem.Items,
                Active = true
            };

            if (!string.IsNullOrWhiteSpace(autoItem.ZipCodeString)) {
                List<string> zips = autoItem.ZipCodeString.Trim().Replace(" ", "").Split(',').ToList();

                if (zips.Count > 0) {
                    i.AutoItemZips = new List<CPP.Data.DB.Entities.AutoItemZip>();
                    foreach (var zip in zips) {
                        if (zip.Length != 5 || !Int32.TryParse(zip, out _)) {
                            continue;
                        }
                        var z = new DB.Entities.AutoItemZip {
                            Zip = zip,
                            AutoItem = i
                        };
                        i.AutoItemZips.Add(z);
                    }
                }
            }

            _db.Add(i);
            await _db.SaveChangesAsync();

            autoItem.AutoItemId = i.AutoItemId;
            return autoItem;
        }



        public async Task<AutoItemUploadResult> ProcessFromUpload(List<AutoItemUploadValidated> records) {
            var results = new AutoItemUploadResult();

            foreach (var item in records) {

                using var _db = new DB.CPPContext(_options);

                DB.Entities.AutoItem i = new DB.Entities.AutoItem {
                    Name = item.Name,
                    Description = item.Description,
                    CustomerId = item.CustomerId,
                    State = item.State,
                    Active = true
                };

                if (!string.IsNullOrWhiteSpace(item.ZipCodes)) {
                    List<string> zips = item.ZipCodes.Trim().Replace(" ", "").Split(',').ToList();

                    if (zips.Count > 0) {
                        i.AutoItemZips = new List<CPP.Data.DB.Entities.AutoItemZip>();
                        foreach (var zip in zips) {
                            if (zip.Length != 5 || !Int32.TryParse(zip, out _)) {
                                continue;
                            }
                            var z = new DB.Entities.AutoItemZip {
                                Zip = zip,
                                AutoItem = i
                            };
                            i.AutoItemZips.Add(z);
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(item.Items)) {
                    List<string> newItems = item.Items.Trim().Replace(" ", "").Split(',').ToList();

                    if (newItems.Count > 0) {
                        i.AutoItemMappings = new List<CPP.Data.DB.Entities.AutoItemMapping>();


                        using var _db2 = new DB.CPPContext(_options);

                        foreach (var ni in newItems) {
                            var existingItem = _db2.Items.Where(x => x.Name.ToLower() == ni.ToLower() && x.Active == true).AsNoTracking().FirstOrDefault();

                            if(existingItem != null) {
                                var z = new DB.Entities.AutoItemMapping {
                                    ItemId = existingItem.ItemId,
                                    AutoItem = i
                                };
                                i.AutoItemMappings.Add(z);
                            }
                        }
                    }
                }

                _db.Add(i);
                await _db.SaveChangesAsync();

                results.RecordsAdded += 1;
            }

            return results;
        }

        public async Task<List<Item>> GetItems(string state, string zip, long? customerId = null)
        {
            List<Item> items = new();

            bool searchByState = !string.IsNullOrWhiteSpace(state);
            bool searchByZip = !string.IsNullOrWhiteSpace(zip);
            if (searchByState || searchByZip || customerId.HasValue)
            {
                await using DB.CPPContext db = new(_options);

                var query = db.AutoItems
                    .Include(i => i.AutoItemZips)
                    .Include(i => i.AutoItemMappings)
                        .ThenInclude(m => m.Item)
                    .Where(i => i.Active)
                    .Where(i => !i.CustomerId.HasValue || i.CustomerId == customerId)
                    .Where(i => (i.State == null && i.AutoItemZips.Count == 0) ||
                                (searchByState && i.State.ToUpper() == state.ToUpper()) ||
                                (searchByZip && i.AutoItemZips.Any(z => z.Zip == zip)));

                var autoItems = await query.ToListAsync();

                items = autoItems
                    .SelectMany(i => i.AutoItemMappings.Select(m => m.Item))
                    .Select(ItemMapper.Map)
                    .ToList();
            }

            return items;
        }
    }
}
