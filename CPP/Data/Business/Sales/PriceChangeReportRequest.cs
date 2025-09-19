using System;


namespace CPP.Data.Business.Sales
{
    public class PriceChangeReportRequest {
        public long CustomerId { get; set; }

        public string SalesRep { get; set; } = "";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
