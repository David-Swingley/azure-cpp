using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ItemGroup
    {
        public ItemGroup()
        {
            #region Generated Constructor
            ItemGroupMappings = new HashSet<ItemGroupMapping>();
            #endregion

            //override the HashSet to use a list instead
            //for using json patch to replace items
            ItemGroupMappings = new List<ItemGroupMapping>();
        }

        #region Generated Properties
        public long ItemGroupId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<ItemGroupMapping> ItemGroupMappings { get; set; }

        #endregion

    }
}
