using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.CustomerLogins
{
    // This class is used to update CustomerLogin and partially Customer
    // Including Customer in CustomerLogin will expose too much of Customer properties
    public class CustomerAccount : CustomerLogin
    {
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmail { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmailCC1 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmailCC2 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmailCC3 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmailCC4 { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string BillToEmailCC5 { get; set; }

        public int CustomerType { get; set; }
    }
}
