using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Uploads
{
    public class LocationEmailsUpload : IValidatableObject
    {
        private readonly EmailAddressAttribute _emailAddressAttribute = new();

        [Required]
        public long CPPCustId { get; set; }

        [Required]
        public long LocationId { get; set; }

        public string QRCodeEmail { get; set; }

        public string BillToEmail { get; set; }

        public string EmailCC1 { get; set; }

        public string EmailCC2 { get; set; }

        public string EmailCC3 { get; set; }

        public string EmailCC4 { get; set; }

        public string EmailCC5 { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(QRCodeEmail) && !_emailAddressAttribute.IsValid(QRCodeEmail))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(QRCodeEmail)),
                    new[] { nameof(QRCodeEmail) });
            }

            if (!string.IsNullOrWhiteSpace(BillToEmail) && !_emailAddressAttribute.IsValid(BillToEmail))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(BillToEmail)),
                    new[] { nameof(BillToEmail) });
            }

            if (!string.IsNullOrWhiteSpace(EmailCC1) && !_emailAddressAttribute.IsValid(EmailCC1))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(EmailCC1)),
                    new[] { nameof(EmailCC1) });
            }

            if (!string.IsNullOrWhiteSpace(EmailCC2) && !_emailAddressAttribute.IsValid(EmailCC2))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(EmailCC2)),
                    new[] { nameof(EmailCC2) });
            }

            if (!string.IsNullOrWhiteSpace(EmailCC3) && !_emailAddressAttribute.IsValid(EmailCC3))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(EmailCC3)),
                    new[] { nameof(EmailCC3) });
            }

            if (!string.IsNullOrWhiteSpace(EmailCC4) && !_emailAddressAttribute.IsValid(EmailCC4))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(EmailCC4)),
                    new[] { nameof(EmailCC4) });
            }

            if (!string.IsNullOrWhiteSpace(EmailCC5) && !_emailAddressAttribute.IsValid(EmailCC5))
            {
                yield return new ValidationResult(
                    _emailAddressAttribute.FormatErrorMessage(nameof(EmailCC5)),
                    new[] { nameof(EmailCC5) });
            }
        }
    }

    public class LocationEmailsUploadValidated : LocationEmailsUpload
    {
        public bool IsValid { get; set; }

        public string ValidationMessage { get; set; }
    }

    public class LocationEmailsUploadResult
    {
        public int RecordsUpdated { get; set; }
    }
}
