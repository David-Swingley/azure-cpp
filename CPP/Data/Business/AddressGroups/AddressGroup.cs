using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.AddressGroups
{
    public class AddressGroup : IValidatableObject
    {
        private readonly EmailAddressAttribute _emailAddressAttribute = new();

        [Required]
        public long AddressGroupId { get; set; }

        [Required]
        [Display(Name = "Customer")]
        public long CustomerId { get; set; }

        [Required]
        [Display(Name = "Name")]
        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email")]
        public string BillToEmail { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email CC #1")]
        public string BillToEmailCC1 { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email CC #2")]
        public string BillToEmailCC2 { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email CC #3")]
        public string BillToEmailCC3 { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email CC #4")]
        public string BillToEmailCC4 { get; set; }

        [MaxLength(100)]
        [Display(Name = "Bill-to-Email CC #5")]
        public string BillToEmailCC5 { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(BillToEmail) && !_emailAddressAttribute.IsValid(BillToEmail))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmail)),
                    new[] { nameof(BillToEmail) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmailCC1) && !_emailAddressAttribute.IsValid(BillToEmailCC1))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmailCC1)),
                    new[] { nameof(BillToEmailCC1) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmailCC2) && !_emailAddressAttribute.IsValid(BillToEmailCC2))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmailCC2)),
                    new[] { nameof(BillToEmailCC2) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmailCC3) && !_emailAddressAttribute.IsValid(BillToEmailCC3))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmailCC3)),
                    new[] { nameof(BillToEmailCC3) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmailCC4) && !_emailAddressAttribute.IsValid(BillToEmailCC4))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmailCC4)),
                    new[] { nameof(BillToEmailCC4) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmailCC5) && !_emailAddressAttribute.IsValid(BillToEmailCC5))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmailCC5)),
                    new[] { nameof(BillToEmailCC5) });
            }
        }
    }
}
