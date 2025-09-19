using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class UpdateOrderItem
    {
        public UpdateOrderItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long UpdateOrderItemId { get; set; }

        public long UpdateOrderId { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        #endregion

        #region Generated Relationships
        public virtual UpdateOrder UpdateOrder { get; set; }

        #endregion

    }
}
