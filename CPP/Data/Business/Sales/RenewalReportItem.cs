using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

namespace CPP.Data.Business.Sales
{
    public class RenewalReportItem
    {
        public long CustomerId { get; set; }

        public string CustomerName { get; set; } = "";

        public string CustomerLoginsStr =>
            string.Join(", ", CustomerLogins.Select(l => l.Email));

        public string SalesRep { get; set; } = "";

        public DateTime ExpirationDate { get; set; } = DateTime.Now;

        public int NumberOfLocations { get; set; }

        public bool Prorated { get; set; }

        public decimal Fed1yr { get; set; }

        public decimal Cpp501yr { get; set; }

        public decimal Cpp601yr { get; set; }

        public decimal Cpp801yr { get; set; }

        public decimal Fed2yr { get; set; }

        public decimal Cpp502yr { get; set; }

        public decimal Cpp602yr { get; set; }

        public decimal Cpp802yr { get; set; }

        public decimal Fed3yr { get; set; } 

        public decimal Cpp503yr { get; set; }

        public decimal Cpp603yr { get; set; }

        public decimal Cpp803yr { get; set; }

        [JsonIgnore]
        public List<DB.Entities.CustomerLogin> CustomerLogins { get; set; } = new();
    }
}
