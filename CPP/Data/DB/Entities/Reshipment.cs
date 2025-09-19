using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Reshipment
    {
        public Reshipment()
        {
            #region Generated Constructor
            ReshipmentItems = new HashSet<ReshipmentItem>();
            #endregion
        }

        #region Generated Properties
        public long ReshipmentId { get; set; }

        public long LocationId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string SpecialInstructions { get; set; }

        public bool IsShipped { get; set; }

        public decimal? ShippingCost { get; set; }

        public long? OriginalShippedOrderId { get; set; }

        public DateTime? RequestDate { get; set; }

        public string ShippingCarrier { get; set; }

        public string CustomCode { get; set; }

        [Obsolete("Use AddressGroupId instead")]
        public string AddressBillingGroup { get; set; }

        public string PurchaseOrder { get; set; }

        public long? AddressGroupId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual AddressGroup AddressGroup { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Location Location { get; set; }

        public virtual ShippedOrder OriginalShippedOrder { get; set; }

        public virtual ICollection<ReshipmentItem> ReshipmentItems { get; set; }

        #endregion

    }
}
