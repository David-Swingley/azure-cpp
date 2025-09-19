using CPP.Data.Business.ShippedOrders;
using System;
using System.Collections.Generic;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.Billing;

namespace CPP.Data.Business.Exports {
    public class CATaxCountCSVMap : ClassMap<CATaxCountItem> {

        public CATaxCountCSVMap() {
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);
            Map(m => m.ItemTotal);
            Map(m => m.TaxTotal);
        }
    }
}
