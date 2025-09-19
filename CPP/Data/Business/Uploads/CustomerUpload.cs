using System;
using System.ComponentModel.DataAnnotations;
using CPP.Data.Business.Validation;
using CsvHelper.Configuration;

namespace CPP.Data.Business.Uploads
{
    public class CustomerUpload
    {
        [Required]
        [MinLength(5)]
        [MaxLength(150)]
        public string Name { get; set; }
        
        [Required]
        [CustomerTypeValidation]
        public string CustomerType { get; set; }
        
        [Required]
        public byte? DefaultPlanYear { get; set; }
        
        [Required]
        [ShipMethodValidation]
        public string DefaultShippingMethod { get; set; }
        
        [MaxLength(50)]
        public string SalesRep { get; set; }
        
        public string BlanketPO { get; set; }
        
        [MaxLength(10)]
        public string CustomCode { get; set; }
        
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string BillToEmail { get; set; }
        
        [MaxLength(100)]
        public string EmailCC1 { get; set; }
        
        [MaxLength(100)]
        public string EmailCC2 { get; set; }
        
        [MaxLength(100)]
        public string EmailCC3 { get; set; }
        
        [MaxLength(100)]
        public string EmailCC4 { get; set; }
        
        [MaxLength(100)]
        public string EmailCC5 { get; set; }
        
        [Required]
        [InvoiceFrequencyValidation]
        public string InvoiceFrequency { get; set; }
        
        [Required]
        [InstallmentFrequencyValidation]
        public string InstallmentFrequency { get; set; }
        
        [Required]
        public string ByLocation { get; set; }
        
        [Required]
        public string ByAddressGroup { get; set; }
        
        [Required]
        public string ByPurchaseOrder { get; set; }
        
        [Required]
        public string ManualUpload { get; set; }
        
        [Required]
        public string BillingTerms { get; set; }
        
        public DateTime? SubscriptionEndDateEntered { get; set; }
        
        [MaxLength(1000)]
        public string Notes { get; set; }
        
        [MaxLength(150)]
        public string Memo { get; set; }
        
        public decimal? PricingNewOrderShippingCost { get; set; }
        
        public decimal? Pricing1CPP50 { get; set; }
        
        public decimal? Pricing2CPP50 { get; set; }
        
        public decimal? Pricing3CPP50 { get; set; }
        
        public decimal? PricingEcomplianceSingle { get; set; }
        
        public decimal? PricingEcomplianceAllUS { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string LoginName { get; set; }
        
        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        public string LoginEmail { get; set; }
        
        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        public string LoginPassword { get; set; }
        
        public string OutsolveId { get; set; }
    }
    
    public class CustomerUploadMap : ClassMap<CustomerUpload>
    {
        public CustomerUploadMap()
        {
            Map(m => m.Name).Name("Name");
            Map(m => m.CustomerType).Name("CustomerType");
            Map(m => m.DefaultPlanYear).Name("DefaultPlanYear");
            Map(m => m.DefaultShippingMethod).Name("DefaultShippingMethod");
            Map(m => m.SalesRep).Name("SalesRep");
            Map(m => m.BlanketPO).Name("BlanketPO");
            Map(m => m.CustomCode).Name("CustomCode");
            Map(m => m.BillToEmail).Name("BillToEmail");
            Map(m => m.EmailCC1).Name("EmailCC1");
            Map(m => m.EmailCC2).Name("EmailCC2");
            Map(m => m.EmailCC3).Name("EmailCC3");
            Map(m => m.EmailCC4).Name("EmailCC4");
            Map(m => m.EmailCC5).Name("EmailCC5");
            Map(m => m.InvoiceFrequency).Name("InvoiceFrequency");
            Map(m => m.InstallmentFrequency).Name("InstallmentFrequency");
            Map(m => m.ByLocation).Name("ByLocation");
            Map(m => m.ByAddressGroup).Name("ByAddressGroup");
            Map(m => m.ByPurchaseOrder).Name("ByPurchaseOrder");
            Map(m => m.ManualUpload).Name("ManualUpload");
            Map(m => m.BillingTerms).Name("BillingTerms");
            Map(m => m.SubscriptionEndDateEntered).Name("SubscriptionEndDateEntered")
                .TypeConverterOption.Format(new string[] {
                    "MM/dd/yyyy",
                    "M/d/yyyy",
                });
            Map(m => m.Notes).Name("Notes");
            Map(m => m.Memo).Name("Memo");
            Map(m => m.PricingNewOrderShippingCost).Name("Pricing-NewOrderShippingCost");
            Map(m => m.Pricing1CPP50).Name("Pricing-1CPP 50");
            Map(m => m.Pricing2CPP50).Name("Pricing-2CPP 50");
            Map(m => m.Pricing3CPP50).Name("Pricing-3CPP 50");
            Map(m => m.PricingEcomplianceSingle).Name("Pricing-EcomplianceSingle");
            Map(m => m.PricingEcomplianceAllUS).Name("Pricing-EcomplianceAllUS");
            Map(m => m.LoginName).Name("LoginName");
            Map(m => m.LoginEmail).Name("LoginEmail");
            Map(m => m.LoginPassword).Name("LoginPassword");
            Map(m => m.OutsolveId).Name("OutsolveId");
        }
    }
}