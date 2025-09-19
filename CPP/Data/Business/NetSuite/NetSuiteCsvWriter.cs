using System.Collections.Generic;
using System.Globalization;
using System.IO;

using CsvHelper;
using CsvHelper.Configuration;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteCsvWriter
    {
        public void CreateNetSuiteOrderExport(IList<NetSuiteOrderExportImport> data, string pathPattern)
        {
            CreateCSV<NetSuiteOrderExportImport, NetSuiteOrderExportImportMap>(pathPattern, data);
        }

        private void CreateCSV<T, TM>(string path, IList<T> data)
            where TM : ClassMap<T>
        {
            using var writeFile = new StreamWriter(path);
            var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<TM>();

            csv.WriteHeader<T>();
            csv.NextRecord();

            csv.WriteRecords(data);
        }
    }
}