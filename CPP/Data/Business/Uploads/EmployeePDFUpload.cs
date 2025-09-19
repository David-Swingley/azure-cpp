using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace CPP.Data.Business.Uploads {
    public class EmployeePDFUpload {

        [Required]
        [MinLength(1)]
        [MaxLength(1)]
        [Display(Name = "Action")]
        [RegularExpression(@"^[AaUuDd'\s]{1,1}$")]
        public string Action { get; set; }
        //A = add, U = update, D = delete

        public long? CustomerId { get; set; }

        private string name;
        [MaxLength(50)]
        public string Name {
            get => name;

            set => name = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string email;
        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string Email {
            get => email;

            set => email = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }


        private string pdfStates;
        [MaxLength(250)]
        public string PDFStates {
            get => pdfStates;

            set => pdfStates = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }


        private string pdfStatesSpanish;
        [MaxLength(250)]
        public string PDFStatesSpanish {
            get => pdfStatesSpanish;

            set => pdfStatesSpanish = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        [Required]
        [DataType(DataType.Date)]
        public DateTime RenewalDate { get; set; }

    }


    public class EmployeePDFUploadCSVMap : ClassMap<EmployeePDFUpload> {
        public EmployeePDFUploadCSVMap() {
            Map(m => m.Action);
            Map(m => m.Name);
            Map(m => m.CustomerId).Optional();
            Map(m => m.Email);
            Map(m => m.PDFStates);
            Map(m => m.PDFStatesSpanish);
            Map(m => m.RenewalDate).TypeConverterOption.Format("M/d/yyyy");
        }
    }

    public class EmployeePDFUploadValidated : EmployeePDFUpload {
        public object this[string propertyName] {
            get { return this.GetType().GetProperty(propertyName).GetValue(this, null); }
        }

        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; }
    }

    public class EmployeePDFUploadResult {
        public int RecordsAdded { get; set; } = 0;
        public int RecordsUpdated { get; set; } = 0;
        public int RecordsDeleted { get; set; } = 0;
    }
}
