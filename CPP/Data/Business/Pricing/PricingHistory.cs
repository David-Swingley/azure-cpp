using System;

namespace CPP.Data.Business.Pricing
{
    public class PricingHistory
    {
        public long PricingHistoryId { get; set; }
        
        public long CustomerId { get; set; }
        
        public string Name { get; set; }
        
        public decimal OldPrice { get; set; }
        
        public decimal NewPrice { get; set; }
        
        public DateTime DateChanged { get; set; }
    }
}