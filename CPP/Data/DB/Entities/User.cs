using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class User
    {
        public User()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long UserId { get; set; }

        public string UserName { get; set; }

        public string Hash { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public short LoginAttempts { get; set; }

        public bool MustChangePassword { get; set; }

        public bool Active { get; set; }

        public string Nonce { get; set; }

        public long RoleId { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Role Role { get; set; }

        #endregion

    }
}
