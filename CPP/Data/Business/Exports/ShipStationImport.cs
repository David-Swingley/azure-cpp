using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace CPP.Data.Business.Exports
{
    public class ShipStationImportCSVMap : ClassMap<ShipStationImport>
    {
        public ShipStationImportCSVMap()
        {
            Map(m => m.TrackingOrderID);
            Map(m => m.ShipDate).TypeConverterOption.Format("M/d/yyyy");
            Map(m => m.ShipReason);
            Map(m => m.CustomerID);
            Map(m => m.AddressID);
            Map(m => m.Email);
            Map(m => m.Invoice);
            Map(m => m.Company);
            Map(m => m.Contact);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);
            Map(m => m.Phone);
            Map(m => m.Quantity);
            Map(m => m.Item);
            Map(m => m.Description);
            Map(m => m.SpecialInstructions);
            Map(m => m.Memo);
            Map(m => m.TrackingNumber).TypeConverterOption.Format("'{0}");
            Map(m => m.TrackingStatus).Convert(args => {
                return args.Value.TrackingStatus.ToStringCustom();
            });
            Map(m => m.DateDelivered).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.Carrier);
        }
    }
}
