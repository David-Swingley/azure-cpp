using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderLocation
    {
        public MultiOrderLocation()
        {
            #region Generated Constructor
            MultiOrderLocationItems = new HashSet<MultiOrderLocationItem>();
            #endregion

            MultiOrderLocationItems = new List<MultiOrderLocationItem>();
        }

        #region Generated Properties
        public long LocationId { get; set; }

        public long OrderId { get; set; }

        public int? SubId { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public DateTime? DateShipped { get; set; }

        public string TrackingNumber { get; set; }

        public bool EmailSent { get; set; }

        public string ShippingCarrier { get; set; }

        public decimal ShippingCost { get; set; }

        public bool NeedsExport { get; set; }

        public string AddressBillingGroup { get; set; }

        public long? OriginalLocationId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<MultiOrderLocationItem> MultiOrderLocationItems { get; set; }

        public virtual MultiOrderOrder MultiOrderOrder { get; set; }

        #endregion

    }
}
