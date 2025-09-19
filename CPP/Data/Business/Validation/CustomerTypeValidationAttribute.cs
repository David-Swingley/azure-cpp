using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CPP.Data.Business.Customers;

namespace CPP.Data.Business.Validation
{
    public class CustomerTypeValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var validationValue = value?.ToString();
            
            if (string.IsNullOrEmpty(validationValue))
            {
                return ValidationResult.Success;
            }
            if (Enum.TryParse((string?)value, out CustomerType customerType))
            {
                return ValidationResult.Success;
            }
            
            return new ValidationResult(ErrorMessage ?? "Incorrect value '" + validationValue + "'");
            
        }
        
        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name);
        }
    }
}