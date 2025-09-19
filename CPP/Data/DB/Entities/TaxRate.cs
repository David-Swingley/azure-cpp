using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class TaxRate
    {
        public TaxRate()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long TaxRateId { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public decimal Rate { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
