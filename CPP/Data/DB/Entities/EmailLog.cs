using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class EmailLog
    {
        public EmailLog()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long EmailLogId { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public int Type { get; set; }

        public int Status { get; set; }

        public string Sender { get; set; }

        public string Recipient { get; set; }

        public DateTime Created { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
