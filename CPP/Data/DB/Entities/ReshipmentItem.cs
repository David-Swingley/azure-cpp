using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ReshipmentItem
    {
        public ReshipmentItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public int ReshipmentItemId { get; set; }

        public long ReshipmentId { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Reshipment Reshipment { get; set; }

        #endregion

    }
}
