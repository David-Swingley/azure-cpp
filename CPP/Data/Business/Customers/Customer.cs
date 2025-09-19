using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Uploads;

using SystemOriginEnum = CPP.Data.Business.Customers.SystemOrigin;

namespace CPP.Data.Business.Customers
{
    public class Customer : IValidatableObject
    {
        private readonly RequiredAttribute _requiredAttribute = new();
        private readonly EmailAddressAttribute _emailAddressAttribute = new();

        [Required]
        public long CustomerId { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(150)]
        [Display(Name = "Name", Description = "Sets the name for the customer.", Prompt = "Unique customer name")]
        public string Name { get; set; }

        [MaxLength(150)]
        [Display(Name = "Memo", Description = "Customer memo/note field.", Prompt = "Special customer notes")]
        public string Memo { get; set; }

        [Required]
        [Display(Name = "Customer Active")]
        public bool Active { get; set; } = true;

        [Required]
        [Display(Name = "Default Shipping Method", Description = "Shipping Method to use for new locations.", Prompt = "Customer default shipping provider")]
        public string DefaultShippingCarrier { get; set; }

        [Required]
        [Display(Name = "Email Renewals", Description = "Sets if the system should send renewal reminder emails")]
        public bool EmailRenewals { get; set; } = true;

        [Required]
        [Display(Name = "Email Tracking", Description = "Sets if the system should send tracking update emails")]
        public bool EmailTracking { get; set; } = true;

        [Required]
        [Display(Name = "Email Shipments", Description = "Sets if the system should send shipment emails")]
        public bool EmailShipments { get; set; } = true;

        [Required]
        [Display(Name = "Is Pro Rated", Description = "Sets if the system should use a common expiration date for new locations")]
        public bool IsProRated { get; set; } = true;

        [Required]
        [Display(Name = "Manual Upload", Description = "Sets if the system should require manual invoice uploads for this customer")]
        public bool ManualUpload { get; set; } = false;

        [Required]
        [Display(Name = "Require Replacement Approval", Description = "Sets if the system should send an email for replacement requests")]
        public bool RequireReplacementApproval { get; set; }

        [Required]
        [Display(Name = "Use Auto Add-ons", Description = "Sets if the system should auto add items to this customer based on rules")]

        public bool UseAutoAddons { get; set; } = true;

        [Required]
        [Display(Name = "Is Distributor", Description = "Sets if the system should ignore the default plan year as this customer has multiple plan years")]
        public bool IsDistributor { get; set; }

        public string IntranetKey { get; set; }

        [MaxLength(50)]
        [Required]
        [Display(Name = "Initial User's Name", Description = "Sets the name for the login", Prompt = "Customer login name")]
        public string InitialUserName { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        [Display(Name = "Initial User's Email", Description = "Sets the email for the customer login.", Prompt = "Unique customer email address")]
        public string InitialUserEmail { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        [Display(Name = "Initial User's Password", Description = "Sets the login password", Prompt = "Sets the login password")]
        public string InitialUserPassword { get; set; }

        public DateTime? MostUsedEndDate { get; set; }

        public int LoginCount { get; set; }

        public int LocationCount { get; set; }

        public List<CustomerLogins.CustomerLogin> Logins { get; internal set; }

        [MaxLength(10)]
        [Display(Name = "Custom Code", Description = "Sets the custom code for this customer", Prompt = "ex. C123")]
        public string CustomCode { get; set; }

        public byte? DefaultPlanYear { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Notes", Description = "Customer notes", Prompt = "Internal customer notes")]
        public string Notes { get; set; }

        public string EComplianceLocationName { get; set; }

        public string EComplianceLocationAttention { get; set; }

        public string EComplianceLocationAddress1 { get; set; }

        public string EComplianceLocationAddress2 { get; set; }

        public string EComplianceLocationCity { get; set; }

        public string EComplianceLocationState { get; set; }

        public string EComplianceLocationZip { get; set; }

        public string EComplianceLocationPhone { get; set; }

        public long? EComplianceLocationAddressGroupId { get; set; }

        public string EComplianceLocationPurchaseOrder { get; set; }

        public string TelecommuteStates { get; set; }

        public string TelecommuteStatesSpanish { get; set; }

        public string TelecommuteProvinces { get; set; }

        public string TelecommuteProvincesFrench { get; set; }

        public DateTime? TelecommuteRenewalDate { get; set; }

        public int TelecommuteRenewalYears { get; set; } = 1;

        public Pricing.Pricing Pricing { get; set; }

        public List<ValidationContainer<NetSuiteOrderExportImport>> InitialLocations { get; set; } = new();

        public bool UploadPricing { get; set; }
        
        [MaxLength(1000)]
        public string EmployeePDFEmail { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Sales Rep")]
        public string SalesRep { get; set; } = "";

        [Display(Name = "Subscription End Date")]
        public DateTime? SubscriptionEndDate { get; set; }

        [Required]
        [Display(Name = "Billing Term", Description = "Billing Term", Prompt = "Billing Term")]
        public int BillingTermId { get; set; } = 2;

        [MaxLength(100)]
        [EmailAddress]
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

        public int? InstallmentFrequency { get; set; }

        [Required]
        [Display(Name = "Invoice Frequency")]
        public byte? InvoiceFrequency { get; set; }

        [Required]
        [Display(Name = "Consolidate by Location", Description = "Sets if Consolidated Invoice should be filtered by location")]
        public bool ConsolidatedByLocation { get; set; }

        [Required]
        [Display(Name = "Consolidated by Address Group", Description = "Sets if Consolidated Invoice should be filtered by address group")]
        public bool ConsolidatedByAddressGroup { get; set; }

        [Required]
        [Display(Name = "Consolidated by Purchase Order", Description = "Sets if Consolidated Invoice should be filtered by purchase order")]
        public bool ConsolidatedByPurchaseOrder { get; set; }

        [Required]
        [Display(Name = "Customer Type")]
        public int? CustomerType { get; set; }

        public string OutsolveId { get; set; }

        public string BlanketPurchaseOrder { get; set; }

        [Required]
        [Display(Name = "System Origin")]
        public int SystemOrigin { get; set; } = -1;

        public List<AddressGroup> AddressGroups { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (SystemOrigin == SystemOriginEnum.CPP.ToInt())
            {
                if (!IsDistributor && !DefaultPlanYear.HasValue)
                {
                    yield return new ValidationResult(
                        _requiredAttribute.FormatErrorMessage(nameof(DefaultPlanYear)),
                        new[] { nameof(DefaultPlanYear) });
                }

                if (IsProRated && !SubscriptionEndDate.HasValue)
                {
                    yield return new ValidationResult(
                        _requiredAttribute.FormatErrorMessage(nameof(SubscriptionEndDate)),
                        new[] { nameof(SubscriptionEndDate) });
                }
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
