using System;

using CPP.Data.Business.ShippedOrders;
using CPP.Data.NetSuite;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteFileRequest
    {
        public SourceSystem System { get; set; }

        public ShippedOrderType[] IncludedOrderTypes { get; set; } = Array.Empty<ShippedOrderType>();

        public ShippedOrderType[] ExcludedOrderTypes { get; set; } = Array.Empty<ShippedOrderType>();
    }
}
