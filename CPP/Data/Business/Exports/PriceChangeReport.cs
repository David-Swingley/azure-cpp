using CPP.Data.Business.Sales;
using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class PriceChangeReportMap : ClassMap<PriceChangeReportItem>
    {
        public PriceChangeReportMap()
        {
            Map(m => m.CustomerId);
            Map(m => m.CustomerName);
            Map(m => m.SalesRep);
            Map(m => m.DateChanged).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.OldPrice);
            Map(m => m.NewPrice);
            Map(m => m.PriceChange);
        }
    }
}