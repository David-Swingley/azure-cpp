using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.DB;
using CPP.Data.DB.Entities;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Tasks
{
    public class CustomItemsActions
    {
        private const string CustomItemSuffix = "-C";

        private readonly DbContextOptions<CPPContext> _options;

        public CustomItemsActions(DbContextOptions<CPPContext> options)
        {
            _options = options;
        }

        public async Task<bool> RemoveCustomItems()
        {
            await using CPPContext db = new(_options);

            await ProcessCPP(db);
            await ProcessMultiOrder(db);

            return true;
        }

        private static async Task ProcessCPP(CPPContext db)
        {
            var items = await db.Items.ToListAsync();
            var customItems = items.Where(i => i.Name.EndsWith(CustomItemSuffix, StringComparison.OrdinalIgnoreCase)).ToList();

            Dictionary<long, long> replacementMap = new();

            foreach (Item customItem in customItems)
            {
                string replacementItemName =
                    customItem.Name.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);
                Item replacementItem = items.FirstOrDefault(i =>
                    string.Equals(i.Name, replacementItemName, StringComparison.OrdinalIgnoreCase));
                if (replacementItem != null)
                {
                    replacementMap.Add(customItem.ItemId, replacementItem.ItemId);
                }
            }

            await ProcessLocationItems(db);
            await ProcessShippedOrderItems(db);
            await ProcessReplacementOrderItems(db);
            await ProcessUpdateOrderItems(db);
            await ProcessReshipmentItems(db);

            await using var transaction = await db.Database.BeginTransactionAsync();

            if (customItems.Count > 0)
            {
                await ProcessItemGroups(db, replacementMap);
                await ProcessAutoItems(db, replacementMap);
                await ProcessItems(db, customItems);
            }

            await transaction.CommitAsync();
        }

        private static async Task ProcessLocationItems(CPPContext db)
        {
            var customItems = await db.LocationItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (LocationItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessItemGroups(CPPContext db, Dictionary<long, long> replacementMap)
        {
            var mappings = await db.ItemGroupMappings.ToListAsync();
            var customMappings = mappings.Where(m => replacementMap.ContainsKey(m.ItemId)).ToList();

            if (customMappings.Count > 0)
            {
                foreach (ItemGroupMapping customMapping in customMappings)
                {
                    long replacementItemId = replacementMap[customMapping.ItemId];
                    ItemGroupMapping replacementMapping = mappings.FirstOrDefault(m =>
                        m.ItemId == replacementItemId && m.ItemGroupId == customMapping.ItemGroupId);
                    if (replacementMapping == null)
                    {
                        replacementMapping = new()
                        {
                            ItemId = replacementItemId,
                            ItemGroupId = customMapping.ItemGroupId
                        };

                        db.Add(replacementMapping);
                    }

                    db.Remove(customMapping);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessAutoItems(CPPContext db, Dictionary<long, long> replacementMap)
        {
            var mappings = await db.AutoItemMappings.ToListAsync();
            var customMappings = mappings.Where(m => replacementMap.ContainsKey(m.ItemId)).ToList();

            if (customMappings.Count > 0)
            {
                foreach (AutoItemMapping customMapping in customMappings)
                {
                    long replacementItemId = replacementMap[customMapping.ItemId];
                    AutoItemMapping replacementMapping = mappings.FirstOrDefault(m =>
                        m.ItemId == replacementItemId && m.AutoItemId == customMapping.AutoItemId);
                    if (replacementMapping == null)
                    {
                        replacementMapping = new()
                        {
                            ItemId = replacementItemId,
                            AutoItemId = customMapping.AutoItemId
                        };

                        db.Add(replacementMapping);
                    }

                    db.Remove(customMapping);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessItems(CPPContext db, List<Item> customItems)
        {
            db.RemoveRange(customItems);
            await db.SaveChangesAsync();
        }

        private static async Task ProcessShippedOrderItems(CPPContext db)
        {
            var customItems = await db.ShippedOrderItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (ShippedOrderItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessReplacementOrderItems(CPPContext db)
        {
            var customItems = await db.ReplacementOrderItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (ReplacementOrderItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessUpdateOrderItems(CPPContext db)
        {
            var customItems = await db.UpdateOrderItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (UpdateOrderItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessReshipmentItems(CPPContext db)
        {
            var customItems = await db.ReshipmentItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (ReshipmentItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessMultiOrder(CPPContext db)
        {
            var items = await db.MultiOrderItems.ToListAsync();
            var customItems = items.Where(i => i.Name.EndsWith(CustomItemSuffix, StringComparison.OrdinalIgnoreCase)).ToList();

            Dictionary<long, long> replacementMap = new();

            foreach (MultiOrderItem customItem in customItems)
            {
                string replacementItemName =
                    customItem.Name.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);
                MultiOrderItem replacementItem = items.FirstOrDefault(i =>
                    string.Equals(i.Name, replacementItemName, StringComparison.OrdinalIgnoreCase));
                if (replacementItem != null)
                {
                    replacementMap.Add(customItem.ItemId, replacementItem.ItemId);
                }
            }

            await ProcessMultiOrderLocationItems(db);

            await using var transaction = await db.Database.BeginTransactionAsync();

            if (customItems.Count > 0)
            {
                await ProcessMultiOrderAutoItems(db, replacementMap);
                await ProcessMultiOrderItems(db, customItems);
            }

            await transaction.CommitAsync();
        }

        private static async Task ProcessMultiOrderLocationItems(CPPContext db)
        {
            var customItems = await db.MultiOrderLocationItems
                .Where(i => i.Item.Contains(CustomItemSuffix))
                .ToListAsync();
            if (customItems.Count > 0)
            {
                foreach (MultiOrderLocationItem customItem in customItems)
                {
                    customItem.Item = customItem.Item.Replace(CustomItemSuffix, string.Empty, StringComparison.OrdinalIgnoreCase);

                    db.Update(customItem);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessMultiOrderAutoItems(CPPContext db, Dictionary<long, long> replacementMap)
        {
            var mappings = await db.MultiOrderAutoItemMappings.ToListAsync();
            var customMappings = mappings.Where(m => replacementMap.ContainsKey(m.ItemId)).ToList();

            if (customMappings.Count > 0)
            {
                foreach (MultiOrderAutoItemMapping customMapping in customMappings)
                {
                    long replacementItemId = replacementMap[customMapping.ItemId];
                    MultiOrderAutoItemMapping replacementMapping = mappings.FirstOrDefault(m =>
                        m.ItemId == replacementItemId && m.AutoItemId == customMapping.AutoItemId);
                    if (replacementMapping == null)
                    {
                        replacementMapping = new()
                        {
                            ItemId = replacementItemId,
                            AutoItemId = customMapping.AutoItemId
                        };

                        db.Add(replacementMapping);
                    }

                    db.Remove(customMapping);
                }

                await db.SaveChangesAsync();
            }
        }

        private static async Task ProcessMultiOrderItems(CPPContext db, List<MultiOrderItem> customItems)
        {
            db.RemoveRange(customItems);
            await db.SaveChangesAsync();
        }
    }
}
