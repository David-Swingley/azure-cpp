using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;

using CsvHelper.Configuration;

using Haukcode.DotNetTracking;

namespace CPP.Data.Business.Exports
{
    public class ShippedOrderCSVMap : ClassMap<ShippedOrder>
    {
        public ShippedOrderCSVMap()
        {
            Map(m => m.TrackingNumber);
            Map(m => m.TrackingUrl);
            Map(m => m.DateProcessed).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.ShipmentDescription);
            Map(m => m.InvoiceNumber);
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);
            Map(m => m.Phone);
            Map(m => m.ComplianceCode);
            Map(m => m.TrackingStatus).Convert(args => args.Value.TrackingStatus.ToStringCustom());
            Map(m => m.DateDelivered).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.Carrier);
        }
    }
}
