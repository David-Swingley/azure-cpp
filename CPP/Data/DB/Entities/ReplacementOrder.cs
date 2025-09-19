using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ReplacementOrder
    {
        public ReplacementOrder()
        {
            #region Generated Constructor
            ReplacementOrderItems = new HashSet<ReplacementOrderItem>();
            #endregion

            // DO NOT DELETE TO MAKE JsonPatch WORK!
            ReplacementOrderItems = new List<ReplacementOrderItem>();
        }

        #region Generated Properties
        public long ReplacementOrderId { get; set; }

        public long LocationId { get; set; }

        public long CustomerId { get; set; }

        public DateTime RequestDate { get; set; }

        public string InvoiceNumber { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string SpecialInstructions { get; set; }

        public bool IsShipped { get; set; }

        public DateTime? ShippedDate { get; set; }

        public string TrackingNumber { get; set; }

        public string Phone { get; set; }

        public bool? DoNotBill { get; set; }

        public string ShippingCarrier { get; set; }

        public string CustomCode { get; set; }

        [Obsolete("Use AddressGroupId instead")]
        public string AddressBillingGroup { get; set; }

        public string PurchaseOrder { get; set; }

        public decimal? ShippingCost { get; set; }

        public long? AddressGroupId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual AddressGroup AddressGroup { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Location Location { get; set; }

        public virtual ICollection<ReplacementOrderItem> ReplacementOrderItems { get; set; }

        #endregion

    }
}
