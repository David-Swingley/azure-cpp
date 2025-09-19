using CPP.Data.Business.ShippedOrders;
using System;
using System.Collections.Generic;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports {
    public class ShipmentQueueCSVMap : ClassMap<ShipmentQueues.ShipmentQueueItem> {

        public ShipmentQueueCSVMap() {
            Map(m => m.LocationId);
            Map(m => m.LocationEndDate);
            Map(m => m.ShipmentName);
            Map(m => m.Invoice);
            Map(m => m.CustomerName);
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);
            Map(m => m.Email);
            Map(m => m.Item);
            Map(m => m.Quantity);
            Map(m => m.ComplianceCode);
        }
    }
}
