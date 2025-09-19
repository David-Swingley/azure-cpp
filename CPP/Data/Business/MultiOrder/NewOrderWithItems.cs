using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.Customers;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Uploads;

namespace CPP.Data.Business.MultiOrder
{
    public class NewOrderWithItems
    {
        [Required]
        public long OrderId { get; set; }

        [Required]
        public long? CustomerId { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(150)]
        [Display(Name = "Customer Name", Description = "Sets the name of the customer for the order.", Prompt = "Customer Name")]
        public string Name { get; set; }

        [MaxLength(150)]
        [Display(Name = "Memo", Description = "Customer memo/note field.", Prompt = "Special customer notes")]
        public string Memo { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email", Description = "Sets the email address of the customer for the order.", Prompt = "Email address")]
        public string Email { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Quote Number", Description = "Sets the quote number for the order.", Prompt = "Quote Number")]
        public string QuoteNumber { get; set; }

        [Required]
        [MinLength(10)]
        [MaxLength(30)]
        [Display(Name = "Phone", Description = "Sets the phone number of the customer for the order.", Prompt = "Phone Number")]
        public string Phone { get; set; }

        public byte Status { get; set; }

        [Required]
        [Display(Name = "NetSuite Customer Id", Prompt = "NetSuite Customer Id")]
        public string NetSuiteCustomerId { get; set; }

        [Display(Name = "Special Instructions", Prompt = "Special Instructions")]
        public string SpecialInstructions { get; set; }

        [Display(Name = "Sales Rep", Prompt = "Sales Rep")]
        [Required]
        public string SalesRep { get; set; }

        [MaxLength(10)]
        [Display(Name = "Custom Code", Description = "Sets the custom code for this customer", Prompt = "ex. C123")]
        public string CustomCode { get; set; }

        [Display(Name = "Purchase Order", Prompt = "Purchase Order")]
        public string PurchaseOrder { get; set; }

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
        [Display(Name = "Manual Upload", Description = "Sets if the system should require manual invoice uploads for this customer")]
        public bool ManualUpload { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email CC #1", Prompt = "Email address")]
        public string BillToEmailCC1 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email CC #2", Prompt = "Email address")]
        public string BillToEmailCC2 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email CC #3", Prompt = "Email address")]
        public string BillToEmailCC3 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email CC #4", Prompt = "Email address")]
        public string BillToEmailCC4 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Bill-to-Email CC #5", Prompt = "Email address")]
        public string BillToEmailCC5 { get; set; }

        [Required]
        [Display(Name = "Billing Term", Description = "Billing Term", Prompt = "Billing Term")]
        public int BillingTermId { get; set; } = 2;

        [Required]
        [Display(Name = "Customer Type")]
        public int? CustomerType { get; set; }

        public int? InstallmentFrequency { get; set; }

        [Required]
        [Display(Name = "Invoice Frequency")]
        public byte InvoiceFrequency { get; set; } = Customers.InvoiceFrequency.Daily.ToByte();

        [Display(Name = "Future Ship Date", Prompt = "Optional: Enter a future ship date")]
        public DateTime? DateToShipLater { get; set; }

        public List<ValidationContainer<NetSuiteOrderExport>> Locations { get; set; } = new();
        
        [Display(Name = "Location Name", Prompt = "Location Name")]
        public string LocationName { get; set; }
        
        [Display(Name = "Attention", Prompt = "Attention")]
        public string LocationAttention { get; set; }
        
        [Display(Name = "Address 1", Prompt = "Address 1")]
        public string LocationAddress1 { get; set; }
        
        [Display(Name = "Address 2", Prompt = "Address 2")]
        public string LocationAddress2 { get; set; }
        
        [Display(Name = "City", Prompt = "City")]
        public string LocationCity { get; set; }
        
        [Display(Name = "State", Prompt = "State")]
        public string LocationState { get; set; }
        
        [Display(Name = "Zip", Prompt = "Zip")]
        public string LocationZip { get; set; }
        
        [Required]
        [Display(Name = "Default Shipping Method", Prompt = "Default Shipping Method")]
        public string DefaultShippingMethod { get; set; }
        
        [Display(Name = "Shipping Method", Prompt = "Shipping Method")]
        public string LocationShippingMethod { get; set; }
        
        [Display(Name = "Shipping Cost", Prompt = "Shipping Cost")]
        public decimal? LocationShippingCost { get; set; }

        [Display(Name = "Address Billing Group", Prompt = "Address Billing Group")]
        public string LocationAddressBillingGroup { get; set; }
        
        public IList<NetSuiteOrderItemExport> Items { get; set; } = new List<NetSuiteOrderItemExport>();
    }
}
