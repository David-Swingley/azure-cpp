namespace CPP.Data.Business.Customers
{
    public class CustomerSearchResponse
    {
        public long CustomerId { get; set; }

        public string Name { get; set; }

        public bool Active { get; set; }

        public string Memo { get; set; }

        public string SalesRep { get; set; }

        public int LoginCount { get; internal set; }

        public int LocationCount { get; internal set; }

        public string SystemOrigin { get; internal set; }
    }
}
