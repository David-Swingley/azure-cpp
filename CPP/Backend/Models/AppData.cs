using System;

namespace CPP.Backend.Models
{
    public class AppData
    {
        public UserData User = new();
        public ConfigData Config = new();
        public RoutingData Routing = new();

        public class UserData
        {
            public long Id { get; set; }

            public string Name { get; set; }

            public string Key { get; set; }

            public DateTime Expires { get; set; }
        }

        public class ConfigData
        {
            public string ApiUrl { get; set; }

            public string BaseUrl { get; set; }
        }

        public class RoutingData
        {
            public string Controller { get; set; }

            public string Action { get; set; }

            public string XsrfToken { get; set; }
        }
    }
}
