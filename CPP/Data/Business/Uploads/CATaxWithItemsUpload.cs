using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CPP.Data.Business.Uploads {
    public class CATaxWithItemsUpload {
        private string name;
        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        public string Name {
            get => name;

            set => name = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string attention;
        [MaxLength(100)]
        public string Attention {
            get => attention;

            set => attention = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string address1;
        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string Address1 {
            get => address1;
            
            set => address1 = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }


        private string address2;
        [MaxLength(100)]
        public string Address2 {
            get => address2;

            set => address2 = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string city;
        [Required]
        [MinLength(1)]
        [MaxLength(50)]
        public string City {
            get => city;

            set => city = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string state;
        [Required]
        [MinLength(2)]
        [MaxLength(2)]
        public string State {
            get => state;

            set => state = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
        }

        private string zip;
        [Required]
        [MinLength(4)]
        [MaxLength(10)]
        public string Zip {
            get => zip;

            set {
                zip = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty).Trim();
                if (value.Length == 4) {
                    zip = "0" + value;
                }
            } 
        }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string Item1 { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public string Desc1 { get; set; }

        [Required]
        [Range(1, 999)]
        public short? Qty1 { get; set; }


        [Required]
        [Range(0, 9999.99)]
        public decimal Price1 { get; set; }


        public string Item2 { get; set; }
        public string Desc2 { get; set; }
        public short? Qty2 { get; set; }
        public decimal Price2 { get; set; }

        public string Item3 { get; set; }
        public string Desc3 { get; set; }
        public short? Qty3 { get; set; }
        public decimal Price3 { get; set; }

        public string Item4 { get; set; }
        public string Desc4 { get; set; }
        public short? Qty4 { get; set; }
        public decimal Price4 { get; set; }

        public string Item5 { get; set; }
        public string Desc5 { get; set; }
        public short? Qty5 { get; set; }
        public decimal Price5 { get; set; }

        public string Item6 { get; set; }
        public string Desc6 { get; set; }
        public short? Qty6 { get; set; }
        public decimal Price6 { get; set; }

        public string Item7 { get; set; }
        public string Desc7 { get; set; }
        public short? Qty7 { get; set; }
        public decimal Price7 { get; set; }

        public string Item8 { get; set; }
        public string Desc8 { get; set; }
        public short? Qty8 { get; set; }
        public decimal Price8 { get; set; }

        public string Item9 { get; set; }
        public string Desc9 { get; set; }
        public short? Qty9 { get; set; }
        public decimal Price9 { get; set; }

        public string Item10 { get; set; }
        public string Desc10 { get; set; }
        public short? Qty10 { get; set; }
        public decimal Price10 { get; set; }
    }


    public class CATaxWithItemsUploadCSVMap : ClassMap<CATaxWithItemsUpload> {
        public CATaxWithItemsUploadCSVMap() {
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip);

            Map(m => m.Item1);
            Map(m => m.Desc1);
            Map(m => m.Qty1);
            Map(m => m.Price1).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item2);
            Map(m => m.Desc2);
            Map(m => m.Qty2);
            Map(m => m.Price2).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item3);
            Map(m => m.Desc3);
            Map(m => m.Qty3);
            Map(m => m.Price3).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item4);
            Map(m => m.Desc4);
            Map(m => m.Qty4);
            Map(m => m.Price4).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item5);
            Map(m => m.Desc5);
            Map(m => m.Qty5);
            Map(m => m.Price5).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item6);
            Map(m => m.Desc6);
            Map(m => m.Qty6);
            Map(m => m.Price6).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item7);
            Map(m => m.Desc7);
            Map(m => m.Qty7);
            Map(m => m.Price7).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item8);
            Map(m => m.Desc8);
            Map(m => m.Qty8);
            Map(m => m.Price8).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item9);
            Map(m => m.Desc9);
            Map(m => m.Qty9);
            Map(m => m.Price9).TypeConverter<BlankDecimalConverter>();
            Map(m => m.Item10);
            Map(m => m.Desc10);
            Map(m => m.Qty10);
            Map(m => m.Price10).TypeConverter<BlankDecimalConverter>();
        }
    }

    public class CATaxWithItemsUploadValidated : CATaxWithItemsUpload {
        public object this[string propertyName] {
            get { return this.GetType().GetProperty(propertyName).GetValue(this, null); }
        }

        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; }
    }


    public class BlankDecimalConverter : DecimalConverter {
        public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData) {
            var numberStyle = memberMapData.TypeConverterOptions.NumberStyles ?? NumberStyles.Number;

            if (string.IsNullOrWhiteSpace(text)) {
                return 0m;
            }

            return base.ConvertFromString(text, row, memberMapData);
        }
    }
}
