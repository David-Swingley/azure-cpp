using System.Linq;

namespace CPP.Data.Business.MultiOrder
{
    public class ShippedOrderMapper
    {
        public static ShippedOrderWithItems Map(DB.Entities.MultiOrderLocation l)
        {
            ShippedOrderWithItems order = new()
            {
                LocationId = l.LocationId,
                OrderId = l.OrderId,
                Name = l.Name,
                Attention = l.Attention,
                Address1 = l.Address1,
                Address2 = l.Address2,
                City = l.City,
                State = l.State,
                Zip = l.Zip,
                DateShipped = l.DateShipped,
                TrackingNumber = l.TrackingNumber,
                EmailSent = l.EmailSent,
                ShippingCarrier = l.ShippingCarrier,
            };

            if (l.MultiOrderOrder != null)
            {
                order.InvoiceNumber = l.MultiOrderOrder.InvoiceNumber;
                order.InvoiceNumberWithSub = l.MultiOrderOrder.InvoiceNumber + "-" + l.SubId;
            }

            if (l.MultiOrderLocationItems != null)
            {
                order.Items = l.MultiOrderLocationItems.ToList();
            }

            return order;
        }
    }
}
