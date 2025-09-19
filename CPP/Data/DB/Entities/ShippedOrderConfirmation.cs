using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ShippedOrderConfirmation
    {
        public ShippedOrderConfirmation()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ShippedOrderId { get; set; }

        public Guid ConfirmationId { get; set; }

        public int Status { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ShippedOrder ShippedOrder { get; set; }

        #endregion

    }
}
