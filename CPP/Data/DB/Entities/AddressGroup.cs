using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class AddressGroup
    {
        public AddressGroup()
        {
            #region Generated Constructor
            FulfillmentOrders = new HashSet<FulfillmentOrder>();
            Locations = new HashSet<Location>();
            ReplacementOrders = new HashSet<ReplacementOrder>();
            Reshipments = new HashSet<Reshipment>();
            ShippedOrders = new HashSet<ShippedOrder>();
            UpdateOrders = new HashSet<UpdateOrder>();
            #endregion
        }

        #region Generated Properties
        public long AddressGroupId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string BillToEmail { get; set; }

        public string BillToEmailCC1 { get; set; }

        public string BillToEmailCC2 { get; set; }

        public string BillToEmailCC3 { get; set; }

        public string BillToEmailCC4 { get; set; }

        public string BillToEmailCC5 { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        public virtual ICollection<FulfillmentOrder> FulfillmentOrders { get; set; }

        public virtual ICollection<Location> Locations { get; set; }

        public virtual ICollection<ReplacementOrder> ReplacementOrders { get; set; }

        public virtual ICollection<Reshipment> Reshipments { get; set; }

        public virtual ICollection<ShippedOrder> ShippedOrders { get; set; }

        public virtual ICollection<UpdateOrder> UpdateOrders { get; set; }

        #endregion

    }
}
