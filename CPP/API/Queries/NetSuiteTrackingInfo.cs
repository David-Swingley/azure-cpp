using System;

using Newtonsoft.Json;

namespace CPP.API.Queries
{
    public class NetSuiteTrackingInfo
    {
        [JsonProperty("order_id")]
        public int OrderId { get; set; }

        [JsonProperty("tracking_number")]
        public string TrackingNumber { get; set; }
    }
}