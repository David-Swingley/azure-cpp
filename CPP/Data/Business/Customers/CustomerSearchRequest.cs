namespace CPP.Data.Business.Customers
{
    public class CustomerSearchRequest
    {
        public string Query { get; set; }

        public sbyte Active { get; set; }

        public string LocationsNumber { get; set; }

        public int? SystemOrigin { get; set; }
    }
}
