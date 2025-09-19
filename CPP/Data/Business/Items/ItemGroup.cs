using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using CPP.Data.DB.Entities;

namespace CPP.Data.Business.Items {
    public class ItemGroup {
        [Required]
        public long ItemGroupId { get; set; } = 0;

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Name", Description = "Sets the name for the item group.", Prompt = "Unique item group name")]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        [Display(Name = "Description", Description = "Item group description.", Prompt = "Item group description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Active")]
        public bool Active { get; set; } = true;

        public int ItemCount { get; set; } = 0;
        public ICollection<ItemGroupMapping> Items { get; set; }
    }
}
