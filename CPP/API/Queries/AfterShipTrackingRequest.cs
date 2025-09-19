namespace CPP.API.Queries
{
    public class AfterShipTrackingRequest
    {
        public long ts { get; set; }

        public string @event { get; set; }

        public string event_id { get; set; }

        public bool is_tracking_first_tag { get; set; }

        public dynamic msg { get; set; }
    }
}
