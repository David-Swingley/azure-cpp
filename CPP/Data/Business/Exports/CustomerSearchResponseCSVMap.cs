using CPP.Data.Business.Customers;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class CustomerSearchResponseCSVMap : ClassMap<CustomerSearchResponse>
    {
        public CustomerSearchResponseCSVMap()
        {
            Map(m => m.CustomerId);
            Map(m => m.Name);
            Map(m => m.Active).Convert(args => args.Value.Active ? "Yes" : "No");
            Map(m => m.LocationCount).Name("Locations");
            Map(m => m.SalesRep);
        }
    }
}
