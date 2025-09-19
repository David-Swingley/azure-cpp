using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

using CPP.Data.Business.Tracking;

using Haukcode.DotNetTracking;

namespace CPP.Data.Business.ShippedOrders
{
    public class ShippedOrder
    {
        public long? ShippedOrderId { get; set; }

        public long? OriginalShippedOrderId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        public string InvoiceNumber { get; internal set; }

        public byte? Status { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Phone { get; set; }

        public long LocationId { get; internal set; }

        public DateTime? DateShipped { get; internal set; }

        public DateTime? DateProcessed { get; internal set; }

        public string DateProcessedString =>
            DateProcessed.HasValue ? DateProcessed.Value.ToString("MM/dd/yyyy") : string.Empty;

        public string TrackingNumber { get; set; }

        public string TrackingUrl
        {
            get
            {
                string trackingUrl = null;

                if (!string.IsNullOrWhiteSpace(TrackingNumber))
                {
                    TrackingNumber trackingNumber = new(TrackingNumber);
                    TrackingType trackingType = trackingNumber.TrackingTypes.FirstOrDefault();
                    if (trackingType != null)
                    {
                        trackingUrl = trackingType.TrackingURL;
                    }
                }

                return trackingUrl;
            }
        }

        public string ShipmentDescription { get; set; }

        public string ItemsString { get; set; }

        public string ComplianceCode { get; set; }

        public TrackingStatus? TrackingStatus { get; set; }

        public string TrackingStatusString => TrackingStatus.ToStringCustom();

        public DateTime? TrackingUpdatedAt { get; set; }

        public string TrackingUpdatedAtString =>
            TrackingUpdatedAt.HasValue ? TrackingUpdatedAt.Value.ToString("MM/dd/yyyy") : string.Empty;

        public DateTime? DateDelivered { get; set; }

        public string DateDeliveredString =>
            DateDelivered.HasValue ? DateDelivered.Value.ToString("MM/dd/yyyy") : string.Empty;

        public string Carrier { get; set; }

        public string SpecialInstructions { get; set; }

        public string CustomCode { get; set; }

        public long? AddressGroupId { get; set; }

        public string PurchaseOrder { get; set; }

        public decimal? ShippingCost { get; set; }

        public ShippedOrderConfirmationStatus? ShipmentConfirmationStatus { get; set; }
    }
}
