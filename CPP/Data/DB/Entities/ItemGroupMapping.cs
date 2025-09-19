using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ItemGroupMapping
    {
        public ItemGroupMapping()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ItemId { get; set; }

        public long ItemGroupId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Item Item { get; set; }

        public virtual ItemGroup ItemGroup { get; set; }

        #endregion

    }
}
