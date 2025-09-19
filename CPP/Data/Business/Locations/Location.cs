using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Items;

namespace CPP.Data.Business.Locations
{
    public class Location : IValidatableObject
    {
        private readonly EmailAddressAttribute _emailAddressAttribute = new();

        [Required]
        public long LocationId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        [Display(Name = "Name", Description = "Sets the name for the location.", Prompt = "Unique location name")]
        public string Name { get; set; }

        public string Attention { get; set; }

        [Required]
        public string Address1 { get; set; }

        public string Address2 { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(10)]
        public string Zip { get; set; }

        public string Phone { get; set; }

        [Required]
        public byte Status { get; set; }

        public string StatusString {
            get
            {
                if (IsOnHold)
                {
                    return "On Hold";
                }

                return Status switch
                {
                    0 => "Inactive",
                    1 => "New",
                    2 => "Active",
                    3 => "Did Not Renew",
                    _ => "Unknown"
                };
            }
        }

        public DateTime? StartDate { get; set; }

        public string StartDateString =>
            StartDate.HasValue ? StartDate.Value.ToString("MM/dd/yyyy") : "";

        public DateTime? EndDate { get; set; }

        public string EndDateString =>
            EndDate.HasValue ? EndDate.Value.ToString("MM/dd/yyyy") : "";
        public string InvoiceNumber { get; set; }

        public IList<FulfillmentItem> Items { get; set; } = new List<FulfillmentItem>();

        public string SpecialInstructions { get; set; }

        public string CustomerMemo { get; set; }

        public string ShippingCarrier { get; set; }
        
        public string? ShippingCarrierFulfillment { get; set; }

        public DateTime? DateToShip { get; set; }

        [Required]
        public byte? PlanYear { get; set; }

        public List<CustomerLogins.CustomerLogin> Emails { get; set; } = new();

        public string CustomerName { get; set; }

        public bool IsBadAddress { get; set; }

        public bool IsOnHold { get; set; }

        public bool IsRenewalRequested { get; set; }

        public bool ReplacementWithin60Days = false;

        public bool RecentOrUpcomingShipment = false;

        public string CustomCode { get; set; }

        public bool HasInitialAddress { get; set; }

        public string NameExtra { get; set; }

        public string AttentionExtra { get; set; }

        public string Address1Extra { get; set; }

        public string Address2Extra { get; set; }

        public string CityExtra { get; set; }

        public string StateExtra { get; set; }

        public string ZipExtra { get; set; }

        public bool NoBill { get; set; }

        public DateTime? OriginalSubscriptionDate { get; set; }

        public string SalesRep { get; set; }

        public string CustomerNotes { get; set; }

        public DateTime? InactiveDate { get; set; }

        public string PurchaseOrder { get; set; }

        public decimal? ShippingCost { get; set; }
        
        public decimal? ShippingCostFulfillment { get; set; }

        [Display(Name = "Address Billing Group")]
        public long? AddressGroupId { get; set; }

        [MaxLength(100)]
        [Display(Name = "QR Code Email")]
        public string QRCodeEmail { get; set; }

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

        public List<AddressGroup> AddressGroups { get; set; } = new();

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

    public class LocationWithReplacements : Location
    {
        public short ReplacementRequestCount { get; set; }

        public DateTime? LastReplacementDate { get; set; }

        public string LastReplacementDateString =>
            LastReplacementDate.HasValue ? LastReplacementDate.Value.ToString("MM/dd/yyyy") : "";
    }
}
