using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Dashboard
    {
        public Dashboard()
        {
            #region Generated Constructor
            Roles = new HashSet<Role>();
            #endregion
        }

        #region Generated Properties
        public long DashboardId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ViewName { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<Role> Roles { get; set; }

        #endregion

    }
}
