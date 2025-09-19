using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderLocationItem
    {
        public MultiOrderLocationItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long LocationItemId { get; set; }

        public long LocationId { get; set; }

        public string Item { get; set; }

        public string Description { get; set; }

        public short Quantity { get; set; }

        public decimal? Price { get; set; }

        #endregion

        #region Generated Relationships
        public virtual MultiOrderLocation MultiOrderLocation { get; set; }

        #endregion

    }
}
