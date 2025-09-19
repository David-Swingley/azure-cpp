namespace CPP.Data.Business.Items
{
    public static class ItemMapper
    {
        public static Item Map(DB.Entities.Item i) =>
            new()
            {
                ItemId = i.ItemId,
                Name = i.Name,
                Description = i.Description,
                Active = i.Active,
                DefaultPrice = i.DefaultPrice,
                FriendlyDescription = i.FriendlyDescription,
            };
    }
}
