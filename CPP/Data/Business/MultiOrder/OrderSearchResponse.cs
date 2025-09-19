using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.MultiOrder {
    public class OrderSearchResponse {
        public long OrderId { get; set; } = 0;

        public string Name { get; set; }

        public string Email { get; set; }

        public string QuoteNumber { get; set; }

        public string InvoiceNumber { get; set; }

        public byte Status { get; set; }
    }
}
