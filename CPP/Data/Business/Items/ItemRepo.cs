using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Cache;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Items
{
    public class ItemRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public ItemRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<Item>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.Items
                            .Select(x => new Item {
                                ItemId = x.ItemId,
                                Name = x.Name,
                                Description = x.Description, 
                                FriendlyDescription = x.FriendlyDescription,
                                Active = x.Active
                            }).OrderBy(x => x.Name).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Item>> SearchAsync(Generic.SearchRequest request) {

            List<Items.Item> results = new List<Items.Item>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var itemQuery = _db.Items.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                var items = await itemQuery.Select(x => new Item {
                    ItemId = x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
                    FriendlyDescription = x.FriendlyDescription,
                    Active = x.Active
                }).AsNoTracking().ToListAsync();
                results.AddRange(items);


                //search description
                itemQuery = _db.Items.Where(x => EF.Functions.Like(x.Description, "%" + request.Query.Replace(" ", "%") + "%"));
                items = await itemQuery.Select(x => new Item {
                    ItemId = x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
                    FriendlyDescription = x.FriendlyDescription,
                    Active = x.Active
                }).AsNoTracking().ToListAsync();
                results.AddRange(items);

                results = results
                              .GroupBy(p => p.ItemId)
                              .Select(g => g.First())
                              .OrderBy(x => x.Name)
                              .ToList();
            }


            return results;
        }

        public async Task<Item> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            return await _db.Items.Where(x => x.ItemId == id).Select(x => new Item {
                ItemId = x.ItemId,
                Name = x.Name,
                Description = x.Description,
                FriendlyDescription = x.FriendlyDescription,
                Active = x.Active,
                DefaultPrice = x.DefaultPrice
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.Items.Where(x => x.ItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Remove(item);
            await _db.SaveChangesAsync();

            CacheHelper.Reset(CacheKeys.Items);

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var item = await _db.Items.Where(x => x.ItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Update(item);
            patch.ApplyTo(item);
            
            await _db.SaveChangesAsync();

            CacheHelper.Reset(CacheKeys.Items);

            return true;
        }

        public async Task<Item> Add(Item item) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.Item i = new() {
                ItemId = item.ItemId,
                Name = item.Name,
                Description = item.Description,
                FriendlyDescription = item.FriendlyDescription,
                Active = true,
                DefaultPrice = item.DefaultPrice
            };

            _db.Update(i);
            await _db.SaveChangesAsync();

            item.ItemId = i.ItemId;

            CacheHelper.Reset(CacheKeys.Items);

            return item;
        }
    }
}
