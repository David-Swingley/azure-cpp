using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Role
    {
        public Role()
        {
            #region Generated Constructor
            Users = new HashSet<User>();
            #endregion
        }

        #region Generated Properties
        public long RoleId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public long DashboardId { get; set; }

        public long MenuId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Dashboard Dashboard { get; set; }

        public virtual Menu Menu { get; set; }

        public virtual ICollection<User> Users { get; set; }

        #endregion
    }
}
