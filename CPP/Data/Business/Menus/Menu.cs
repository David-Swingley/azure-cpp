using CPP.Data.Business.Roles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Menus {
    public class Menu {
        [Required]
        [Display(Name = "Menu", Description = "Sets the menu used for a role.", Prompt = "Please select a menu")]
        public long MenuId { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        [Display(Name = "Menu Name", Prompt = "Name for the menu")]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Description", Prompt = "Description of the menu")]
        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "View Name", Prompt = "Name of the view this menu will render")]
        public string ViewName { get; set; }

    }
}
