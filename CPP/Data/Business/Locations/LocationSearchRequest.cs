using System;

namespace CPP.Data.Business.Locations
{
    public class LocationSearchRequest
    {
        public string Query { get; set; }

        public long? CustomerId { get; set; }

        public DateTime? ExpireDateStart { get; set; }

        public DateTime? ExpireDateEnd { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public long? ItemId { get; set; }

        public string CustomCode { get; set; }

        public sbyte Status { get; set; }

        public bool BadAddress { get; set; }

        public bool RenewalRequested { get; set; }

        public bool OnHold { get; set; } = false;
    }
}
