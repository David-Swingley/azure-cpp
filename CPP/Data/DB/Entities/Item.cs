using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Item
    {
        public Item()
        {
            #region Generated Constructor
            AutoItemMappings = new HashSet<AutoItemMapping>();
            ItemGroupMappings = new HashSet<ItemGroupMapping>();
            #endregion
        }

        #region Generated Properties
        public long ItemId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        public decimal? DefaultPrice { get; set; }

        public string FriendlyDescription { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<AutoItemMapping> AutoItemMappings { get; set; }

        public virtual ICollection<ItemGroupMapping> ItemGroupMappings { get; set; }

        #endregion

    }
}
