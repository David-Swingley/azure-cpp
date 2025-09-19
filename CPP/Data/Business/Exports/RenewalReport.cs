using CPP.Data.Business.Sales;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class RenewalReportCSVMap : ClassMap<RenewalReportItem>
    {
        public RenewalReportCSVMap()
        {
            Map(m => m.CustomerId);
            Map(m => m.CustomerName);
            Map(m => m.CustomerLoginsStr).Name("CustomerContacts");
            Map(m => m.SalesRep);
            Map(m => m.ExpirationDate).TypeConverterOption.Format("MM/dd/yyyy");
            Map(m => m.NumberOfLocations);
            Map(m => m.Prorated);
            Map(m => m.Fed1yr);
            Map(m => m.Cpp501yr);
            Map(m => m.Cpp601yr);
            Map(m => m.Cpp801yr);
            Map(m => m.Fed2yr);
            Map(m => m.Cpp502yr);
            Map(m => m.Cpp602yr);
            Map(m => m.Cpp802yr);
            Map(m => m.Fed3yr);
            Map(m => m.Cpp503yr);
            Map(m => m.Cpp603yr);
            Map(m => m.Cpp803yr);
        }
    }
}
