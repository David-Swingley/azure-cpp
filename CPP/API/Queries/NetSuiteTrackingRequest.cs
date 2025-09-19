using System;
using System.Collections.Generic;

using Newtonsoft.Json;

namespace CPP.API.Queries
{
    public class NetSuiteTrackingRequest
    {
        [JsonProperty("tracking_info")]
        public IList<NetSuiteTrackingInfo> TrackingInfo { get; set; }

        [JsonProperty("source_system")]
        public string SourceSystem { get; set; }
    }
}