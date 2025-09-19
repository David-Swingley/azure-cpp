using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Pricing {
    public class PricingItem {
        public long PricingItemId { get; set; }

        public long CustomerId { get; set; } = 0;

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; } = 0.00m;
    }
}
