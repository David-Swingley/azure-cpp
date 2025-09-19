using System.Collections.Generic;

namespace CPP.Data.Business.Dashboards
{
    public class DashboardResult
    {
        public bool HasUpcomingRenewal { get; set; }

        public int ActiveLocations { get; set; }

        public List<Shipments.UpcomingShipment> UpcomingShipments { get; set; } = new();
    }
}
