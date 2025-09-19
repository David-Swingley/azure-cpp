using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Items
{
    public class MultiOrderItemRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public MultiOrderItemRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public List<Item> List()
        {
            using var db = new DB.CPPContext(_options);

            return db.MultiOrderItems
                .Select(x => new Item
                {
                    ItemId = x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
                    Active = x.Active
                })
                .OrderBy(x => x.Name)
                .ToList();
        }

        public async Task<List<Item>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.MultiOrderItems
                            .Select(x => new Item {
                                ItemId = x.ItemId,
                                Name = x.Name,
                                Description = x.Description, 
                                Active = x.Active
                            }).OrderBy(x => x.Name).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Item>> SearchAsync(Generic.SearchRequest request) {

            List<Items.Item> results = new List<Items.Item>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var itemQuery = _db.MultiOrderItems.Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"));
                var items = await itemQuery.Select(x => new Item {
                    ItemId = x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
                    Active = x.Active
                }).AsNoTracking().ToListAsync();
                results.AddRange(items);


                //search description
                itemQuery = _db.MultiOrderItems.Where(x => EF.Functions.Like(x.Description, "%" + request.Query.Replace(" ", "%") + "%"));
                items = await itemQuery.Select(x => new Item {
                    ItemId = x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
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
            return await _db.MultiOrderItems.Where(x => x.ItemId == id).Select(x => new Item {
                ItemId = x.ItemId,
                Name = x.Name,
                Description = x.Description,
                Active = x.Active,
                DefaultPrice = x.DefaultPrice
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.MultiOrderItems.Where(x => x.ItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Remove(item);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var item = await _db.MultiOrderItems.Where(x => x.ItemId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Update(item);
            patch.ApplyTo(item);
            

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<Item> Add(Item item) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.MultiOrderItem i = new DB.Entities.MultiOrderItem {
                ItemId = item.ItemId,
                Name = item.Name,
                Description = item.Description,
                Active = true,
                DefaultPrice = item.DefaultPrice
            };

            _db.Update(i);
            await _db.SaveChangesAsync();

            item.ItemId = i.ItemId;
            return item;
        }
    }
}
