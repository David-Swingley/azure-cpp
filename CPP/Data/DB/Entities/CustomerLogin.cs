using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class CustomerLogin
    {
        public CustomerLogin()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long LoginId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Hash { get; set; }

        public bool SendNotifications { get; set; }

        public byte LoginType { get; set; }

        public string OldPassword { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        #endregion

    }
}
