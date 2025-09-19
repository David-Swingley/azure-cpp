using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.BillingTerms
{
    public class BillingTerm
    {
        [Required]
        public int BillingTermId { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Name", Description = "Sets the name of the billing term.", Prompt = "Unique billing terms name")]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Key", Description = "Sets the key of the billing term.", Prompt = "Unique billing terms key")]
        public string Key { get; set; }

        [Required]
        public int Order { get; set; }
    }
}