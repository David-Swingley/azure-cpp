using CPP.Data.Business.Pricing;

namespace CPP.Data.Business.Items
{
    public static class FulfillmentItemMapper
    {
        public static FulfillmentItem Map(
            DB.Entities.LocationItem item,
            DB.Entities.Customer customer) =>
            new()
            {
                LocationItemId = item.LocationItemId,
                LocationId = item.LocationId,
                ItemId = item.ItemId,
                Item = item.Item,
                Quantity = item.Quantity,
                Description = item.Description,
                CustomCode = item.CustomCode,
                Price = PricingHelper.GetPrice(item.Item, customer),
            };

        public static FulfillmentItem Map(
            DB.Entities.ReplacementOrderItem item,
            DB.Entities.Customer customer) =>
            new()
            {
                ReplacementOrderItemId = item.ReplacementOrderItemId,
                LocationId = item.ReplacementOrderId,
                Item = item.Item,
                Quantity = item.Quantity,
                Description = item.Description,
                Price = PricingHelper.GetPrice(item, customer),
            };

        public static FulfillmentItem Map(
            DB.Entities.FulfillmentOrderItem item,
            DB.Entities.Customer customer) =>
            new()
            {
                ReplacementOrderItemId = item.FulfillmentOrderItemId,
                LocationId = item.FulfillmentOrderId,
                Item = item.Item,
                Quantity = item.Quantity,
                Description = item.Description,
                Price = PricingHelper.GetPrice(item.Item, customer),
            };

        public static FulfillmentItem Map(
            DB.Entities.UpdateOrderItem item,
            DB.Entities.Customer customer) =>
            new()
            {
                UpdateOrderItemId = item.UpdateOrderItemId,
                LocationId = item.UpdateOrderId,
                Item = item.Item,
                Quantity = item.Quantity,
                Description = item.Description,
                Price = PricingHelper.GetPrice(item.Item, customer),
            };
    }
};