using System;

namespace CPP.Data.Integrations.NetSuite
{
    public class NetSuiteOptions
    {
        public static readonly string SectionKey = "NetSuite";

        public string HmacSecret { get; init; }
    }
}

