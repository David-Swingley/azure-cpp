using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Billing {
    public class PriceItem {
        public string Item { get; set; }

        public short Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
