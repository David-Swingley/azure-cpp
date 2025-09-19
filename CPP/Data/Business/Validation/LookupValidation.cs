using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Lookups;

namespace CPP.Data.Business.Validation
{
    public abstract class LookupValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var dataService = (IDataService)validationContext.GetService(typeof(IDataService));
            var lookupsRepo = dataService?.Lookups;

            var lookupValue = (string?)value;
            
            if (string.IsNullOrEmpty(lookupValue))
            {
                return ValidationResult.Success;
            }
            
            var isValid = GetLookupItems(lookupsRepo)?
                .FirstOrDefault(x => x.Text == lookupValue)?.Value != null;
            
            if (isValid)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage ?? "Incorrect value '" + lookupValue + "'");
        }
        
        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name);
        }
        
        public abstract List<LookupItem>? GetLookupItems(LookupsRepo? lookupsRepo);
    }
}