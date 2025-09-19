using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Uploads;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class AddressGroupCSVMap : ClassMap<AddressGroup>
    {
        public AddressGroupCSVMap()
        {
            Map(m => m.CustomerId).Name(nameof(AddressGroupEmailsUpload.CPPCustId));
            Map(m => m.Name).Name(nameof(AddressGroupEmailsUpload.AddressGroup));
            Map(m => m.BillToEmail).Name(nameof(AddressGroupEmailsUpload.BillToEmail));
            Map(m => m.BillToEmailCC1).Name(nameof(AddressGroupEmailsUpload.EmailCC1));
            Map(m => m.BillToEmailCC2).Name(nameof(AddressGroupEmailsUpload.EmailCC2));
            Map(m => m.BillToEmailCC3).Name(nameof(AddressGroupEmailsUpload.EmailCC3));
            Map(m => m.BillToEmailCC4).Name(nameof(AddressGroupEmailsUpload.EmailCC4));
            Map(m => m.BillToEmailCC5).Name(nameof(AddressGroupEmailsUpload.EmailCC5));
        }
    }
}
