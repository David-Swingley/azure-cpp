using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Exports {

    public class AccountSummary {
        public string Item { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
    }



    public class AccountSummaryCSVMap : ClassMap<AccountSummary> {

        public AccountSummaryCSVMap() {
            Map(m => m.Item);
            Map(m => m.Description);
            Map(m => m.Quantity);
        }
    }
}
