using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ScheduledTask
    {
        public ScheduledTask()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ScheduledTaskId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int Interval { get; set; }

        public bool Active { get; set; }

        public DateTime? LastExecutionTimestamp { get; set; }

        public byte Status { get; set; }

        public string APIMethod { get; set; }

        public string LastErrorMessage { get; set; }

        public bool InDev { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
