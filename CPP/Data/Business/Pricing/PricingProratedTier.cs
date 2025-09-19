using System;

namespace CPP.Data.Business.Pricing
{
    public class PricingProratedTier
    {
        public string Quarter { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }
    }
}
