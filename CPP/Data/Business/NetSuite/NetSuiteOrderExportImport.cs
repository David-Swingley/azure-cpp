using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.Customers;
using CPP.Data.Business.Locations;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteOrderExportImport : NetSuiteOrderExport, IValidatableObject
    {
        [Required]
        [MinLength(1)]
        [MaxLength(1)]
        [Display(Name = "Action")]
        [RegularExpression(@"^[AaUuDdRrBb'\s]{1,1}$")]
        public string Action { get; set; } = "U";
        // N = new, U = update, D = delete, R = renewal, B = bill-only

        [Required]
        public override string CPPCustId { get; set; }

        [Required]
        [Range(0, 2)]
        public override byte? Status { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public override DateTime? SubscriptionStartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public override DateTime? SubscriptionEndDate { get; set; }

        [Required]
        [Range(1, 9)]
        public override string PlanYear { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (validationContext.GetService(typeof(IDataService)) is IDataService dataService)
            {
                long.TryParse(CPPCustId, out long customerId);
                Customer customer = dataService.Customers.GetById(customerId);
                if (customer == null)
                {
                    yield return new ValidationResult(
                        "Customer with the requested ID is not found",
                        new[] { nameof(CPPCustId) });
                }
                else if (customer.SystemOrigin != SystemOrigin.CPP.ToInt())
                {
                    yield return new ValidationResult(
                        "Customer with the requested ID is not CPP originated",
                        new[] { nameof(CPPCustId) });
                }
            }

            if (string.Equals(Action, "B", StringComparison.OrdinalIgnoreCase) &&
                Status != LocationStatus.Active.ToByte())
            {
                yield return new ValidationResult(
                    "Incorrect status value for the bill-only transaction",
                    new[] { nameof(Action), nameof(Status) });
            }
        }
    }

    public class NetSuiteOrderExportImportMap : NetSuiteOrderExportMap<NetSuiteOrderExportImport>
    {
        public NetSuiteOrderExportImportMap()
        {
            MapColumns<NetSuiteOrderExportImport>();
        }

        public new void MapColumns<NetSuiteOrderExportImport>()
        {
            Map(m => m.Action).Index(0);
        }
    }
}
