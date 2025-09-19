using System.Linq;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.CustomerLogins;

namespace CPP.Data.Business.FulfillmentOrders
{
    public static class FulfillmentOrderMapper
    {
        public static FulfillmentOrder Map(DB.Entities.FulfillmentOrder o)
        {
            FulfillmentOrder order = new()
            {
                FulfillmentOrderId = o.FulfillmentOrderId,
                LocationId = o.LocationId,
                CustomerId = o.CustomerId,
                FulfillmentOrderType = o.FulfillmentOrderType,
                RequestDate = o.RequestDate,
                InvoiceNumber = o.InvoiceNumber,
                Name = o.Name,
                Attention = o.Attention,
                Address1 = o.Address1,
                Address2 = o.Address2,
                City = o.City,
                State = o.State,
                Zip = o.Zip,
                Phone = o.Phone,
                ShippingCarrier = o.ShippingCarrier,
                CustomCode = o.CustomCode,
                AddressGroupId = o.AddressGroupId,
                PurchaseOrder = o.PurchaseOrder,
                SpecialInstructions = o.SpecialInstructions,
                ShippingCost = o.ShippingCost,
                IsRenewal = o.IsRenewal,

                Customer = o.Customer,
                AddressGroup = o.AddressGroup,
            };

            if (o.FulfillmentOrderItems != null)
            {
                order.InternalItems = o.FulfillmentOrderItems.ToList();

                foreach (DB.Entities.FulfillmentOrderItem item in order.InternalItems)
                {
                    item.Parent = order;
                }
            }

            if (o.Location != null)
            {
                if (string.IsNullOrWhiteSpace(order.ShippingCarrier))
                {
                    order.ShippingCarrier = o.Location.ShippingCarrier;
                }

                if (string.IsNullOrWhiteSpace(order.CustomCode))
                {
                    order.CustomCode = o.Location.CustomCode;
                }

                order.AddressGroupId ??= o.Location.AddressGroupId;

                if (string.IsNullOrWhiteSpace(order.PurchaseOrder))
                {
                    order.PurchaseOrder = o.Location.PurchaseOrder;
                }

                order.ShippingCost ??= o.Location.ShippingCost;
            }

            if (o.Customer != null)
            {
                if (string.IsNullOrWhiteSpace(order.ShippingCarrier))
                {
                    order.ShippingCarrier = o.Customer.DefaultShippingCarrier;
                }

                if (string.IsNullOrWhiteSpace(order.CustomCode))
                {
                    order.CustomCode = o.Customer.CustomCode;
                }

                if (string.IsNullOrWhiteSpace(order.PurchaseOrder))
                {
                    order.PurchaseOrder = o.Customer.BlanketPurchaseOrder;
                }

                if (!order.ShippingCost.HasValue && o.Customer.Pricings is { Count: > 0 })
                {
                    DB.Entities.Pricing pricing = o.Customer.Pricings.First();

                    order.ShippingCost = pricing.NewOrderShippingCost;
                }

                order.CustomerMemo = o.Customer.Memo;
                order.CustomerNotes = o.Customer.Notes;

                if (o.Customer.CustomerLogins != null)
                {
                    order.Emails = o.Customer.CustomerLogins
                        .Select(x => new CustomerLogin { Email = x.Email })
                        .ToList();
                }

                if (o.Customer.AddressGroups != null)
                {
                    order.AddressGroups = o.Customer.AddressGroups
                        .OrderBy(ag => ag.Name)
                        .Select(AddressGroupMapper.Map)
                        .ToList();
                }
            }

            return order;
        }
    }
}
