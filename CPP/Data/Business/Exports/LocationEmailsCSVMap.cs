using CPP.Data.Business.Uploads;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class LocationEmailsCSVMap : ClassMap<DB.Entities.Location>
    {
        public LocationEmailsCSVMap()
        {
            Map(m => m.CustomerId).Name(nameof(LocationEmailsUpload.CPPCustId));
            Map(m => m.LocationId).Name(nameof(LocationEmailsUpload.LocationId));
            Map(m => m.QRCodeEmail).Name(nameof(LocationEmailsUpload.QRCodeEmail));
            Map(m => m.BillToEmail)
                .Convert(args =>
                {
                    var location = args.Value;
                    
                    if (string.IsNullOrWhiteSpace(location.BillToEmail) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmail))
                    {
                        return location.Customer.BillToEmail;
                    }

                    return location.BillToEmail;
                })
                .Name(nameof(LocationEmailsUpload.BillToEmail));
            Map(m => m.BillToEmailCC1)
                .Convert(args =>
                {
                    var location = args.Value;

                    if (string.IsNullOrWhiteSpace(location.BillToEmailCC1) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmailCC1))
                    {
                        return location.Customer.BillToEmailCC1;
                    }

                    return location.BillToEmailCC1;
                })
                .Name(nameof(LocationEmailsUpload.EmailCC1));
            Map(m => m.BillToEmailCC2)
                .Convert(args =>
                {
                    var location = args.Value;

                    if (string.IsNullOrWhiteSpace(location.BillToEmailCC2) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmailCC2))
                    {
                        return location.Customer.BillToEmailCC2;
                    }

                    return location.BillToEmailCC2;
                })
                .Name(nameof(LocationEmailsUpload.EmailCC2));
            Map(m => m.BillToEmailCC3)
                .Convert(args =>
                {
                    var location = args.Value;

                    if (string.IsNullOrWhiteSpace(location.BillToEmailCC3) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmailCC3))
                    {
                        return location.Customer.BillToEmailCC3;
                    }

                    return location.BillToEmailCC3;
                })
                .Name(nameof(LocationEmailsUpload.EmailCC3));
            Map(m => m.BillToEmailCC4)
                .Convert(args =>
                {
                    var location = args.Value;

                    if (string.IsNullOrWhiteSpace(location.BillToEmailCC4) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmailCC4))
                    {
                        return location.Customer.BillToEmailCC4;
                    }

                    return location.BillToEmailCC4;
                })
                .Name(nameof(LocationEmailsUpload.EmailCC4));
            Map(m => m.BillToEmailCC5)
                .Convert(args =>
                {
                    var location = args.Value;

                    if (string.IsNullOrWhiteSpace(location.BillToEmailCC5) &&
                        !string.IsNullOrWhiteSpace(location.Customer?.BillToEmailCC5))
                    {
                        return location.Customer.BillToEmailCC5;
                    }

                    return location.BillToEmailCC5;
                })
                .Name(nameof(LocationEmailsUpload.EmailCC5));
        }
    }
}
