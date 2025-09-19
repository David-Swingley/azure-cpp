using System;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Tasks
{
    public class ScheduledTask
    {
        public long ScheduledTaskId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public int Interval { get; set; }

        public bool Active { get; set; }

        public DateTime? LastExecutionTimestamp { get; set; }

        [Required]
        public byte Status { get; set; }

        [Required]
        public string APIMethod { get; set; }

        public string LastErrorMessage { get; set; }

        public bool InDev { get; set; }
    }
}
