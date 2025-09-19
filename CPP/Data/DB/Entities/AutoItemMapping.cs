using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class AutoItemMapping
    {
        public AutoItemMapping()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ItemId { get; set; }

        public long AutoItemId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual AutoItem AutoItem { get; set; }

        public virtual Item Item { get; set; }

        #endregion

    }
}
