using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using CPP.Data.DB.Entities;

namespace CPP.Data.Business.Items {
    public class MultiOrderAutoItem {
        [Required]
        public long AutoItemId { get; set; } = 0;

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Name", Description = "Sets the name for the auto item mapping.", Prompt = "Unique auto item name")]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        [Display(Name = "Description", Description = "Auto item map description.", Prompt = "Auto Item description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Active")]
        public bool Active { get; set; } = true;

        [MaxLength(2)]
        [Display(Name = "State", Description = "Auto item state.", Prompt = "Auto Item State")]
        public string State { get; set; }

        [Display(Name = "Zip Codes", Description = "Zip codes (comma seperated)", Prompt = "Auto Item zip codes")]
        public string ZipCodeString { get; set; }

        public int ItemCount { get; set; } = 0;
        public int ZipCount { get; set; } = 0;

        public ICollection<MultiOrderAutoItemMapping> Items { get; set; }
        public ICollection<MultiOrderAutoItemZip> ZipCodes { get;  set; }
    }
}
