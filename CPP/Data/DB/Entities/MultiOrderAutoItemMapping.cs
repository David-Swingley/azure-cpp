using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderAutoItemMapping
    {
        public MultiOrderAutoItemMapping()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ItemId { get; set; }

        public long AutoItemId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual MultiOrderAutoItem MultiOrderAutoItem { get; set; }

        public virtual MultiOrderItem MultiOrderItem { get; set; }

        #endregion

    }
}
