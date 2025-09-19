using CPP.Data.Business.Shipments;

using CsvHelper.Configuration;

namespace CPP.Data.Business.Exports
{
    public class PrintCountItemCSVMap : ClassMap<PrintCountItem>
    {
        public PrintCountItemCSVMap()
        {
            Map(m => m.Item);
            Map(m => m.Description).Name("Custom Code");
            Map(m => m.Quantity);
        }
    }

    public class MultiPrintCountItemCSVMap : ClassMap<PrintCountItem>
    {
        public MultiPrintCountItemCSVMap()
        {
            Map(m => m.Item);
            Map(m => m.Description);
            Map(m => m.Quantity);
        }
    }

    public class UploadCountItemCSVMap : ClassMap<PrintCountItem>
    {
        public UploadCountItemCSVMap()
        {
            Map(m => m.Item);
            Map(m => m.Description);
            Map(m => m.Quantity);
        }
    }
}
