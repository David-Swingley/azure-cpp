using System;

namespace CPP.Data.Business.Tracking
{
    public class TrackingDto
    {
        public string Id { get; set; }

        public DateTime UpdatedAtDate { get; set; }

        public string Carrier { get; set; }

        public TrackingStatus TrackingStatus { get; set; }

        public DateTime? DeliveryDate { get; set; }
    }
}
