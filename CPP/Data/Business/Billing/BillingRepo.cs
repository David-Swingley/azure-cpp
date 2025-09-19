using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Uploads;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace CPP.Data.Business.Billing {
    public class BillingRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public BillingRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<CATaxCountItem>> CountCATaxRecords(List<CATaxWithItemsUploadValidated> records) {
            using var _db = new DB.CPPContext(_options);

            List<CATaxCountItem> results = new List<CATaxCountItem>();

            decimal totalTax = 0m;

            var defaultRate = _db.TaxRates.Where(x => x.State == "CA" && x.ZipCode == null).FirstOrDefault().Rate;

            foreach (var rec in records) {
                decimal zipRate = defaultRate;

                if(rec.State.ToUpper() == "CA") {

                    var zipRateRec = _db.TaxRates.Where(x => x.State == "CA" && x.ZipCode == rec.Zip).FirstOrDefault();

                    if(zipRateRec != null) {
                        zipRate = zipRateRec.Rate;
                    }

                    CATaxCountItem ca = new CATaxCountItem() {
                        Name = rec.Name,
                        Address1 = rec.Address1,
                        Address2 = rec.Address2,
                        Attention = rec.Attention,
                        City = rec.City,
                        State = rec.State,
                        Zip = rec.Zip
                    };

                    decimal itemTotal = 0m;
                    decimal taxTotal = 0m;

                    for (var i = 1; i <= 10; i++) {
                        PriceItem item = new PriceItem();

                        switch (i) {
                            case 1:
                                item.Item = rec.Item1;
                                item.Quantity = rec.Qty1 ?? 0;
                                item.Price = rec.Price1;
                                break;

                            case 2:
                                item.Item = rec.Item2;
                                item.Quantity = rec.Qty2 ?? 0;
                                item.Price = rec.Price2;
                                break;

                            case 3:
                                item.Item = rec.Item3;
                                item.Quantity = rec.Qty3 ?? 0;
                                item.Price = rec.Price3;
                                break;

                            case 4:
                                item.Item = rec.Item4;
                                item.Quantity = rec.Qty4 ?? 0;
                                item.Price = rec.Price4;
                                break;

                            case 5:
                                item.Item = rec.Item5;
                                item.Quantity = rec.Qty5 ?? 0;
                                item.Price = rec.Price5;
                                break;

                            case 6:
                                item.Item = rec.Item6;
                                item.Quantity = rec.Qty6 ?? 0;
                                item.Price = rec.Price6;
                                break;

                            case 7:
                                item.Item = rec.Item7;
                                item.Quantity = rec.Qty7 ?? 0;
                                item.Price = rec.Price7;
                                break;

                            case 8:
                                item.Item = rec.Item8;
                                item.Quantity = rec.Qty8 ?? 0;
                                item.Price = rec.Price8;
                                break;

                            case 9:
                                item.Item = rec.Item9;
                                item.Quantity = rec.Qty9 ?? 0;
                                item.Price = rec.Price9;
                                break;

                            case 10:
                                item.Item = rec.Item10;
                                item.Quantity = rec.Qty10 ?? 0;
                                item.Price = rec.Price10;
                                break;
                        }

                        itemTotal += (item.Quantity * item.Price);
                    }

                    taxTotal = itemTotal * zipRate;

                    ca.ItemTotal = itemTotal.ToString("0.00");
                    ca.TaxTotal = taxTotal.ToString("0.00");

                    results.Add(ca);

                    totalTax += Convert.ToDecimal(ca.TaxTotal);
                }
            }

            CATaxCountItem caTotals = new CATaxCountItem() {
                Name = "Total CA Tax"
            };

            caTotals.TaxTotal = totalTax.ToString("0.00");

            results.Add(caTotals);

            return results;
        }


    }
}
