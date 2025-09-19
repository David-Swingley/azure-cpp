using CPP.Data.Business.Roles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Dashboards {
    public class Dashboard {
        [Required]
        [Display(Name = "Dashboard", Description = "Sets the dashboard used for a role.", Prompt = "Please select a dashboard")]
        public long DashboardId { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        [Display(Name = "Dashboard Name", Prompt = "Name for the dashboard")]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Description", Prompt = "Description of the dashboard")]
        public string Description { get; set; }


        [Required]
        [MaxLength(50)]
        [Display(Name = "View Name", Prompt = "Name of the view this dashboard will render")]
        public string ViewName { get; set; }

    }
}
