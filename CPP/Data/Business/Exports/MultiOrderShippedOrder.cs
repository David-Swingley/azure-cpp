using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class MultiOrderShippedOrderCSVMap : ClassMap<MultiOrder.ShippedOrder>
    {
        public MultiOrderShippedOrderCSVMap()
        {
            Map(m => m.TrackingNumber).TypeConverterOption.Format("{0}");
            Map(m => m.DateShipped).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.EmailSent);
            Map(m => m.InvoiceNumber).TypeConverterOption.Format("{0}");
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);
        }
    }
}
