using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.CustomerEmployeePDFs
{
    public partial class CustomerEmployeePDF
    {
        public long EmployeePDFId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(140)]
        [Display(Name = "Email", Description = "Sets the email for the customer login.", Prompt = "Unique customer email address")]
        public string Email { get; set; }

        public string PDFStates { get; set; }

        public string PDFStatesSpanish { get; set; }


        [Required]
        public DateTime? RenewalDate { get; set; }

    }
}
