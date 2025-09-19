using System;

namespace CPP.Data.Business.Sales
{
    public class RenewalReportRequest
    {
        public long CustomerId { get; set; }

        public string SalesRep { get; set; } = string.Empty;

        public DateTime ExpirationStartDate { get; set; }

        public DateTime ExpirationEndDate { get; set; }
    }
}
