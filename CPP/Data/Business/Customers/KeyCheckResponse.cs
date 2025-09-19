using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Customers {
    public class KeyCheckResponse {
        public bool IsValid { get; set; }
        public long CustomerId { get; set; }

        public string CustomerName { get; set; }
    }
}
