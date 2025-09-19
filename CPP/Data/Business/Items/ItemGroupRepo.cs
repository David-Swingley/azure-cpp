using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.Data.Business.Items {
    public class ItemGroupRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public ItemGroupRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<ItemGroup>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.ItemGroups
                            .Select(x => new ItemGroup {
                                ItemGroupId = x.ItemGroupId,
                                Name = x.Name,
                                Description = x.Description,
                                Active = x.Active
                            }).OrderBy(x => x.Name).AsNoTracking().ToListAsync();

            var mappings = await _db.ItemGroupMappings
                                    .GroupBy(x => x.ItemGroupId)
                                    .Select(g => new {
                                        GroupId = g.Key,
                                        Count = g.Count()

                                    })
                                    .ToListAsync();

            foreach(var i in list) {
                var g = mappings.Where(x => x.GroupId == i.ItemGroupId).FirstOrDefault();

                if (g != null)
                    i.ItemCount = g.Count; 
            }

            return list;
        }

        public async Task<List<ItemGroup>> SearchAsync(Generic.SearchRequest request) {

            List<Items.ItemGroup> results = new List<Items.ItemGroup>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var itemQuery = _db.ItemGroups.Include(x => x.ItemGroupMappings).Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                var items = await itemQuery.Select(x => new ItemGroup {
                    ItemGroupId = x.ItemGroupId,
                    Name = x.Name,
                    Description = x.Description,
                    Active = x.Active,
                    ItemCount = x.ItemGroupMappings.Count
                }).AsNoTracking().ToListAsync();
                results.AddRange(items);


                //search description
                itemQuery = _db.ItemGroups.Include(x => x.ItemGroupMappings).Where(x => EF.Functions.Like(x.Description, "%" + request.Query.Replace(" ", "%") + "%"));
                items = await itemQuery.Select(x => new ItemGroup {
                    ItemGroupId = x.ItemGroupId,
                    Name = x.Name,
                    Description = x.Description,
                    Active = x.Active,
                    ItemCount = x.ItemGroupMappings.Count
                }).AsNoTracking().ToListAsync();
                results.AddRange(items);

                results = results
                              .GroupBy(p => p.ItemGroupId)
                              .Select(g => g.First())
                              .OrderBy(x => x.Name)
                              .ToList();
            }


            return results;
        }

        public async Task<ItemGroup> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            return await _db.ItemGroups.Include(x => x.ItemGroupMappings).ThenInclude(x => x.Item).Where(x => x.ItemGroupId == id).Select(x => new ItemGroup {
                ItemGroupId = x.ItemGroupId,
                Name = x.Name,
                Description = x.Description,
                Active = x.Active,
                Items = x.ItemGroupMappings
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.ItemGroups.Include(x => x.ItemGroupMappings).Where(x => x.ItemGroupId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.RemoveRange(item.ItemGroupMappings);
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

            var item = await _db.ItemGroups.Include(x => x.ItemGroupMappings).Where(x => x.ItemGroupId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }
        
            _db.Update(item);
            patch.ApplyTo(item);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<ItemGroup> Add(ItemGroup itemGroup) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.ItemGroup i = new DB.Entities.ItemGroup {
                ItemGroupId = itemGroup.ItemGroupId,
                Name = itemGroup.Name,
                Description = itemGroup.Description,
                Active = true
            };


            using (var transaction = await _db.Database.BeginTransactionAsync()) {
                try {
                    _db.Add(i);
                    await _db.SaveChangesAsync();

                    List<DB.Entities.ItemGroupMapping> mappings = new List<DB.Entities.ItemGroupMapping>();
                    foreach (var item in itemGroup.Items) {
                        DB.Entities.ItemGroupMapping igm = new DB.Entities.ItemGroupMapping {
                            ItemGroupId = i.ItemGroupId,
                            ItemId = item.ItemId
                        };
                        mappings.Add(igm);

                    }
                    _db.AddRange(mappings);
                    await _db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch {
                    transaction.Rollback();
                    throw;
                }
            }





            itemGroup.ItemGroupId = i.ItemGroupId;
            return itemGroup;
        }
    }
}
