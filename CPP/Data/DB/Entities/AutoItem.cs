using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class AutoItem
    {
        public AutoItem()
        {
            #region Generated Constructor
            AutoItemMappings = new HashSet<AutoItemMapping>();
            AutoItemZips = new HashSet<AutoItemZip>();
            #endregion

            //override the HashSet to use a list instead
            //for using json patch to replace items
            AutoItemMappings = new List<AutoItemMapping>();
            AutoItemZips = new List<AutoItemZip>();
        }

        #region Generated Properties
        public long AutoItemId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public long? CustomerId { get; set; }

        public bool Active { get; set; }

        public string State { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<AutoItemMapping> AutoItemMappings { get; set; }

        public virtual ICollection<AutoItemZip> AutoItemZips { get; set; }

        public virtual Customer Customer { get; set; }

        #endregion

    }
}
