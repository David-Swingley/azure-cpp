using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using System.Dynamic;
using CPP.Data.Business.Uploads;

namespace CPP.Data.Business.Items {
    public class MultiOrderAutoItemRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public MultiOrderAutoItemRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<MultiOrderAutoItem>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.MultiOrderAutoItems
                            .Include(x => x.MultiOrderAutoItemMappings)
                            .Include(x => x.MultiOrderAutoItemZips)
                            .Select(x => new MultiOrderAutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.MultiOrderAutoItemMappings.Count(),
                                ZipCount = x.MultiOrderAutoItemZips.Count()
                            }).OrderBy(x => x.Name).ToListAsync();


            return list;
        }



        public async Task<List<MultiOrderAutoItem>> SearchAsync(Generic.SearchRequest request) {

            List<Items.MultiOrderAutoItem> results = new List<Items.MultiOrderAutoItem>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var items = await _db.MultiOrderAutoItems
                            .Include(x => x.MultiOrderAutoItemMappings)
                            .Include(x => x.MultiOrderAutoItemZips)
                            .Select(x => new MultiOrderAutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.MultiOrderAutoItemMappings.Count(),
                                ZipCount = x.MultiOrderAutoItemZips.Count()
                            })
                            .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"))
                            .OrderBy(x => x.Name).ToListAsync();
                results.AddRange(items);


                //search description
                items = await _db.MultiOrderAutoItems
                            .Include(x => x.MultiOrderAutoItemMappings)
                            .Include(x => x.MultiOrderAutoItemZips)
                            .Select(x => new MultiOrderAutoItem {
                                AutoItemId = x.AutoItemId,
                                Name = x.Name,
                                Description = x.Description,
                                State = x.State,
                                Active = x.Active,
                                ItemCount = x.MultiOrderAutoItemMappings.Count(),
                                ZipCount = x.MultiOrderAutoItemZips.Count()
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


        public async Task<MultiOrderAutoItem> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.MultiOrderAutoItems
                                    .Include(x => x.MultiOrderAutoItemZips)
                                    .Include(x => x.MultiOrderAutoItemMappings)
                                        .ThenInclude(x => x.MultiOrderItem)
                                    .Where(x => x.AutoItemId == id)
                                    .Select(x => new MultiOrderAutoItem {
                AutoItemId = x.AutoItemId,
                Name = x.Name,
                State = x.State,
                Description = x.Description,
                Active = x.Active,
                ZipCodes = x.MultiOrderAutoItemZips,
                Items = x.MultiOrderAutoItemMappings
            }).FirstOrDefaultAsync();


            item.ZipCodeString = String.Join(", ", item.ZipCodes.Select(x => x.Zip));

            return item;

        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.MultiOrderAutoItems
                                    .Include(x => x.MultiOrderAutoItemZips)
                                    .Include(x => x.MultiOrderAutoItemMappings)
                                    .Where(x => x.AutoItemId == id)
                                    .FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(item.MultiOrderAutoItemZips);
                    await _db.SaveChangesAsync();

                    _db.RemoveRange(item.MultiOrderAutoItemMappings);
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

            var item = await _db.MultiOrderAutoItems
                                    .Include(x => x.MultiOrderAutoItemZips)
                                    .Include(x => x.MultiOrderAutoItemMappings)
                                    .Where(x => x.AutoItemId == id)
                                    .FirstOrDefaultAsync();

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
                if (item.MultiOrderAutoItemZips != null) {  //remove all current zip codes
                    for (var i = item.MultiOrderAutoItemZips.Count - 1; i >= 0; i--) {
                        Microsoft.AspNetCore.JsonPatch.Operations.Operation op = new Microsoft.AspNetCore.JsonPatch.Operations.Operation {
                            op = "remove",
                            path = "/multiOrderAutoItemZips/" + i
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
                        path = "/multiOrderAutoItemZips/-"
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

        public async Task<MultiOrderAutoItem> Add(MultiOrderAutoItem autoItem) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.MultiOrderAutoItem i = new DB.Entities.MultiOrderAutoItem {
                Name = autoItem.Name,
                Description = autoItem.Description,
                State = autoItem.State,
                MultiOrderAutoItemZips = autoItem.ZipCodes,
                MultiOrderAutoItemMappings = autoItem.Items,
                Active = true
            };

            if (!string.IsNullOrWhiteSpace(autoItem.ZipCodeString)) {
                List<string> zips = autoItem.ZipCodeString.Trim().Replace(" ", "").Split(',').ToList();

                if (zips.Count > 0) {
                    i.MultiOrderAutoItemZips = new List<CPP.Data.DB.Entities.MultiOrderAutoItemZip>();
                    foreach (var zip in zips) {
                        if (zip.Length != 5 || !Int32.TryParse(zip, out _)) {
                            continue;
                        }
                        var z = new DB.Entities.MultiOrderAutoItemZip {
                            Zip = zip,
                            MultiOrderAutoItem = i
                        };
                        i.MultiOrderAutoItemZips.Add(z);
                    }
                }
            }

            _db.Add(i);
            await _db.SaveChangesAsync();

            autoItem.AutoItemId = i.AutoItemId;
            return autoItem;
        }



    }
}
