using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class PricingItem
    {
        public PricingItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long PricingItemId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        #endregion

    }
}
