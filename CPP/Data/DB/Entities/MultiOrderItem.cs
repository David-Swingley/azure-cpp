using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderItem
    {
        public MultiOrderItem()
        {
            #region Generated Constructor
            MultiOrderAutoItemMappings = new HashSet<MultiOrderAutoItemMapping>();
            #endregion
        }

        #region Generated Properties
        public long ItemId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        public decimal? DefaultPrice { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<MultiOrderAutoItemMapping> MultiOrderAutoItemMappings { get; set; }

        #endregion

    }
}
