using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class CustomerEmployeePDF
    {
        public CustomerEmployeePDF()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long EmployeePDFId { get; set; }

        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PDFStates { get; set; }

        public string PDFStatesSpanish { get; set; }

        public DateTime? RenewalDate { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        #endregion

    }
}
