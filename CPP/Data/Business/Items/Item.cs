using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Items {
    public class Item {
        [Required]
        public long ItemId { get; set; } = 0;

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Name", Description = "Sets the name for the item.", Prompt = "Unique item name")]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        [Display(Name = "Description", Description = "Item description.", Prompt = "Item description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Active")]
        public bool Active { get; set; } = true;

        [Display(Name = "Default Price", Description = "Item's default price in invoice", Prompt = "Item price")]
        public decimal? DefaultPrice { get; set; } = 0.00m;

        [MaxLength(150)]
        [Display(Name = "Friendly Description", Description = "Friendly description.", Prompt = "Friendly description")]
        public string FriendlyDescription { get; set; }
    }
}
