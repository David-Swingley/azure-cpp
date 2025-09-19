using System;
using System.Collections.Generic;

using Newtonsoft.Json;

namespace CPP.API.Queries
{
    public class NetSuiteInvoiceRequest
    {
        [JsonProperty("invoice_info")]
        public IList<NetSuiteInvoiceInfo> InvoiceInfo { get; set; }

        [JsonProperty("source_system")]
        public string SourceSystem { get; set; }
    }
}