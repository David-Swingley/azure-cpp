using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Session
    {
        public Session()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long SessionId { get; set; }

        public string SessionKey { get; set; }

        public long UserId { get; set; }

        public DateTime Expires { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
