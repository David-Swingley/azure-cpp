using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Uploads
{
    public class PricingUpload
    {
        [Required]
        [Range(0, long.MaxValue)]
        public long CustomerId { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Fed1yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp501yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp601yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp801yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Fed2yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp502yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp602yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp802yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Fed3yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp503yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp603yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal Cpp803yr { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal NewOrderShippingCost { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal ReplacementShippingCost { get; set; }

        [Range(0, 9999.99)]
        public decimal Preorder { get; set; }

        [Range(0, 9999.99)]
        public decimal PreOrderShippingCost { get; set; }

        [Range(0, 9999.99)]
        public decimal CanadianShippingCost { get; set; }
        
        [Range(0, 9999.99)]
        public decimal Replacement50 { get; set; }
    }

    public class PricingUploadValidated : PricingUpload
    {
        public bool IsValid { get; set; }

        public string ValidationMessage { get; set; }
    }

    public class PricingUploadResult
    {
        public int RecordsAdded { get; set; }

        public int RecordsUpdated { get; set; }

        public int ItemRecordsAdded { get; set; }

        public int ItemRecordsUpdated { get; set; }
    }
}
