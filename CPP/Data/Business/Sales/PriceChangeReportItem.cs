using System;

namespace CPP.Data.Business.Sales
{
    public class PriceChangeReportItem
    {
        public long CustomerId { get; set; }

        public string CustomerName { get; set; } = "";

        public string SalesRep { get; set; } = "";

        public DateTime DateChanged { get; set; } = DateTime.Now;
        
        public decimal OldPrice { get; set; }
        
        public decimal NewPrice { get; set; }
        
        public string PriceChange { get; set; }
    }
}
