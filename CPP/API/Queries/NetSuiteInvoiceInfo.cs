using System;

using Newtonsoft.Json;

namespace CPP.API.Queries
{
    public class NetSuiteInvoiceInfo
    {
        [JsonProperty("order_id")]
        public int OrderId { get; set; }

        [JsonProperty("invoice_number")]
        public string InvoiceNumber { get; set; }
    }
}