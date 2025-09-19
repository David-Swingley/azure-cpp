using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class AutoItemZip
    {
        public AutoItemZip()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long AutoItemZipId { get; set; }

        public long AutoItemId { get; set; }

        public string Zip { get; set; }

        #endregion

        #region Generated Relationships
        public virtual AutoItem AutoItem { get; set; }

        #endregion

    }
}
