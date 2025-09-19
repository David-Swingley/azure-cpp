using System;
using System.Collections.Generic;
using System.Linq;
using CPP.Data.Business.NetSuite;

namespace CPP.Data.DB.Entities
{
    public partial class ShippedOrder : INetSuiteOrder
    {
        public ShippedOrder()
        {
            #region Generated Constructor
            OriginalReshipments = new HashSet<Reshipment>();
            ShippedOrderItems = new HashSet<ShippedOrderItem>();
            #endregion
        }

        #region Generated Properties
        public long ShippedOrderId { get; set; }

        public long LocationId { get; set; }

        public long CustomerId { get; set; }

        public string InvoiceNumber { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Phone { get; set; }

        public DateTime? DateProcessed { get; set; }

        public string TrackingNumber { get; set; }

        public DateTime? DateShipped { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateModified { get; set; }

        public string ShipmentName { get; set; }

        public byte Status { get; set; }

        public bool IsImported { get; set; }

        public bool? IsReship { get; set; }

        public bool NeedsExport { get; set; }

        public bool IsRenewal { get; set; }

        public decimal? ShippingCost { get; set; }

        public long? OriginalShippedOrderId { get; set; }

        public bool? DoNotTrack { get; set; }

        public string TrackingId { get; set; }

        public DateTime? TrackingUpdatedAt { get; set; }

        public string TrackingCarrier { get; set; }

        public int? TrackingStatus { get; set; }

        public DateTime? TrackingDeliveryDate { get; set; }

        public string SpecialInstructions { get; set; }

        public string ComplianceCode { get; set; }

        public string ShippingCarrier { get; set; }

        public int OrderType { get; set; }

        public bool IsInitial { get; set; }

        public string CustomCode { get; set; }

        [Obsolete("Use AddressGroupId instead")]
        public string AddressBillingGroup { get; set; }

        public string PurchaseOrder { get; set; }

        public long? AddressGroupId { get; set; }

        public long? EntityId => ShippedOrderId;

        public ICollection<INetSuiteOrderItem> OrderItems => ShippedOrderItems.Cast<INetSuiteOrderItem>().ToList();

        #endregion

        #region Generated Relationships
        public virtual AddressGroup AddressGroup { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Location Location { get; set; }

        public virtual ICollection<Reshipment> OriginalReshipments { get; set; }

        public virtual ShippedOrderConfirmation ShippedOrderConfirmation { get; set; }

        public virtual ICollection<ShippedOrderItem> ShippedOrderItems { get; set; }

        #endregion

    }
}
