using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderAutoItem
    {
        public MultiOrderAutoItem()
        {
            #region Generated Constructor
            MultiOrderAutoItemMappings = new HashSet<MultiOrderAutoItemMapping>();
            MultiOrderAutoItemZips = new HashSet<MultiOrderAutoItemZip>();
            #endregion

            //override the HashSet to use a list instead
            //for using json patch to replace items
            MultiOrderAutoItemMappings = new List<MultiOrderAutoItemMapping>();
            MultiOrderAutoItemZips = new List<MultiOrderAutoItemZip>();
        }

        #region Generated Properties
        public long AutoItemId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        public string State { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<MultiOrderAutoItemMapping> MultiOrderAutoItemMappings { get; set; }

        public virtual ICollection<MultiOrderAutoItemZip> MultiOrderAutoItemZips { get; set; }

        #endregion

    }
}
