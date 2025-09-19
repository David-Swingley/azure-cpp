using System;

namespace CPP.Frontend.Models
{
    public class AppData
    {
        public ConfigData Config = new();
        public RoutingData Routing = new();
        public UserData User = new();

        public class ConfigData
        {
            public string ApiUrl { get; set; }

            public string AppUrl { get; set; }
        }

        public class RoutingData
        {
            public string Controller { get; set; }

            public string Action { get; set; }

            public string XsrfToken { get; set; }
        }

        public class UserData
        {
            public long UserId { get; set; }

            public string Name { get; set; } = "";

            public long CustomerId { get; set; }

            public string CustomerName { get; set; } = "";

            public bool? CustomerIsDistributor { get; set; }

            public byte? CustomerDefaultPlanYear { get; set; }

            public byte LoginType { get; set; } = 0;

            public DateTime Expires { get; set; }

            public string Key { get; set; }

            public string Url { get; set; }

            public string IntranetKey { get; set; }

            public string TelecommuteStates { get; set; }

            public string TelecommuteProvinces { get; set; }

            public bool UsesEmployeeEmails { get; set; }
        }
    }
}
