using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class NotificationHistory
    {
        public NotificationHistory()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long NotificationHistoryId { get; set; }

        public long LocationId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime DateSent { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        public virtual Location Location { get; set; }

        #endregion

    }
}
