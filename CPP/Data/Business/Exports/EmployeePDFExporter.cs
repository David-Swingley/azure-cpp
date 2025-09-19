using CPP.Data.DB.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using CsvHelper.TypeConversion;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Exports {
    
    public static class EmployeePDFExporter {
        public static List<EmployeePDFListCSV> MapListToCSV(List<CustomerEmployeePDFs.CustomerEmployeePDF> employees) {
            var mapped = new List<EmployeePDFListCSV>();

            foreach (var rec in employees) {
                var item = new EmployeePDFListCSV {
                    CustomerId = rec.CustomerId,
                    Name = rec.Name,
                    Email = rec.Email,
                    PDFStates = rec.PDFStates,
                    PDFStatesSpanish = rec.PDFStatesSpanish,
                    RenewalDate = rec.RenewalDate
                };

                mapped.Add(item);
            }

            return mapped;
        }
    }

    public class EmployeePDFListCSV {
        public long CustomerId { get; set; } = 0;
        public string Name { get; set; }
        public string Email { get; set; }
        public string PDFStates { get; set; }
        public string PDFStatesSpanish { get; set; }
        public DateTime? RenewalDate { get; set; }
    }

    public class EmployeePDFListCSVMap : ClassMap<EmployeePDFListCSV> {

        public EmployeePDFListCSVMap() {
            //Map(m => m.CustomerId).Optional();
            Map(m => m.Name);
            Map(m => m.Email);
            Map(m => m.PDFStates);
            Map(m => m.PDFStatesSpanish);
            Map(m => m.RenewalDate).TypeConverterOption.Format("MM/dd/yyyy");
        }
    }


}
