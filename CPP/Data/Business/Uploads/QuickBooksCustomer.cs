using System;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.Validation;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Uploads
{
    public class QuickBooksCustomer
    {
        [Required]
        public int CPPCustId { get; set; }
        
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string BillToEmail { get; set; }

        public string EmailCC1 { get; set; }

        public string EmailCC2 { get; set; }

        public string EmailCC3 { get; set; }

        public string EmailCC4 { get; set; }

        public string EmailCC5 { get; set; }
        
        [ShipMethodValidation]
        public string ShipMethod { get; set; }
        
        public string ShippingCost { get; set; }
        
        public string InvoiceFrequency { get; set; }
        
        public string InstallmentFrequency { get; set; }
        
        public string ByLocation { get; set; }
        
        public string ByAddressGroup { get; set; }
        
        public string ByPurchaseOrder { get; set; }
        
        public string TermsCode { get; set; }
        
        public DateTime? InactiveDate { get; set; }
        
        public string ManualUpload { get; set; }
    }

    public class QuickBooksNotes
    {
        [Required]
        public int CPPCustId { get; set; }
        
        public string Notes { get; set; }
    }
    
    public class QuickBooksNotesValidated : QuickBooksNotes
    {
        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; } = "";
    }

    public class QuickBooksCustomerValidated : QuickBooksCustomer
    {
        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; } = "";
    }

    public class QuickBooksCustomerResult
    {
        public int RecordsUpdated { get; set; } = 0;
    }

    public class QuickBooksNotesMap : ClassMap<QuickBooksNotes>
    {
        public QuickBooksNotesMap()
        {
            Map(m => m.CPPCustId).Name("CPPCustId");
            Map(m => m.Notes).Name("Notes");
        }
    }
};