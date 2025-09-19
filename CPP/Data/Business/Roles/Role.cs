using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Roles {
    public class Role {
        [Required]
        [Display(Name = "Role", Description = "Sets the role for a user.", Prompt = "Please select a role")]
        public long RoleId { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        [Display(Name = "Name", Prompt = "The name of the role")]
        public string Name { get; set; }

        [MaxLength(100)]
        [Display(Name = "Description", Prompt = "The description of the role")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Dashboard", Description = "Sets the dashboard used for a role.", Prompt = "Please select a dashboard")]
        public long DashboardId { get; set; } = 0;
        public Dashboards.Dashboard Dashboard { get; set; } = null;


        [Required]
        [Display(Name = "Menu", Description = "Sets the menu used for a role.", Prompt = "Please select a menu")]
        public long MenuId { get; set; } = 0;
        public Menus.Menu Menu { get; set; } = null;


        public int UserCount { get; set; } = 0;
    }
}
