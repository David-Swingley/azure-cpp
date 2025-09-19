using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;

namespace CPP.Frontend.Models {
    public class AppData {
        public ConfigData Config = new ConfigData();
        public RoutingData Routing = new RoutingData();


        public class ConfigData {
            public string ApiUrl { get; set; }
            public string AppUrl { get; set; }
        }

        public class RoutingData {
            public string Controller { get; set; }
            public string Action { get; set; }
            public string XsrfToken { get; set; }
        }
    }
}
