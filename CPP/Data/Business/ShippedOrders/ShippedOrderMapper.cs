using System.Linq;

using CPP.Data.Business.Tracking;

namespace CPP.Data.Business.ShippedOrders
{
    public static class ShippedOrderMapper
    {
        public static ShippedOrder Map(DB.Entities.ShippedOrder o)
        {
            ShippedOrder order = new()
            {
                ShippedOrderId = o.ShippedOrderId,
                OriginalShippedOrderId = o.OriginalShippedOrderId,
                CustomerId = o.CustomerId,
                InvoiceNumber = o.InvoiceNumber,
                Status = o.Status,
                Name = o.Name,
                Attention = o.Attention,
                Address1 = o.Address1,
                Address2 = o.Address2,
                City = o.City,
                State = o.State,
                Zip = o.Zip,
                Phone = o.Phone,
                LocationId = o.LocationId,
                DateShipped = o.DateShipped,
                DateProcessed = o.DateProcessed,
                TrackingNumber = o.TrackingNumber,
                ShipmentDescription = o.ShipmentName,
                ComplianceCode = o.ComplianceCode,
                TrackingStatus = o.TrackingStatus.ToTrackingStatusEnum(),
                TrackingUpdatedAt = o.TrackingUpdatedAt,
                DateDelivered = o.TrackingDeliveryDate,
                Carrier = o.TrackingCarrier,
                SpecialInstructions = o.SpecialInstructions,
                CustomCode = o.CustomCode,
                AddressGroupId = o.AddressGroupId,
                PurchaseOrder = o.PurchaseOrder,
                ShippingCost = o.ShippingCost,
            };

            if (o.ShippedOrderConfirmation != null)
            {
                order.ShipmentConfirmationStatus =
                    o.ShippedOrderConfirmation.Status.ToShippedOrderConfirmationStatusEnum();
            }

            if (o.ShippedOrderItems != null)
            {
                order.ItemsString = string.Join(", ", o.ShippedOrderItems.Select(i => i.Item));
            }

            return order;
        }
    }
}
