using CPP.Data.Business.ShippedOrders;
using System;
using System.Collections.Generic;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using CPP.Data.Business.Shipments;

namespace CPP.Data.Business.Exports {
    public class EmailListCSVMap : ClassMap<EmailListItem> {

        public EmailListCSVMap() {
            Map(m => m.Name);
            Map(m => m.Email);
        }
    }
}
