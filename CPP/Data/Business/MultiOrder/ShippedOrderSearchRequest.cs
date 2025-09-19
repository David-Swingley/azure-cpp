using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.MultiOrder {
    public class ShippedOrderSearchRequest {
        public string Query { get; set; }
        public string SearchType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
