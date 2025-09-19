using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Billing {
    public class CATaxCountItem {
        public string Name { get; set; }
        public string Attention { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }

        public string ItemTotal { get; set; }
        public string TaxTotal { get; set; }
    }
}
