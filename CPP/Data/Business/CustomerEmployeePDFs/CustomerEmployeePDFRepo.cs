using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using CPP.Data.Business.Customers;
using Microsoft.VisualBasic.CompilerServices;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using CPP.Data.Business.Uploads;

namespace CPP.Data.Business.CustomerEmployeePDFs {
    public class CustomerEmployeePDFRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public CustomerEmployeePDFRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<CustomerEmployeePDF> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            return await _db.CustomerEmployeePDFs.Where(x => x.EmployeePDFId == id).Select(x => new CustomerEmployeePDF {
                EmployeePDFId = x.EmployeePDFId,
                Name = x.Name,
                Email = x.Email,
                CustomerId = x.CustomerId,
                PDFStates = x.PDFStates,
                PDFStatesSpanish = x.PDFStatesSpanish,
                RenewalDate = x.RenewalDate
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var pdf = await _db.CustomerEmployeePDFs.Where(x => x.EmployeePDFId == id).FirstOrDefaultAsync();

            if (pdf == null) {
                return false;
            }

            _db.Remove(pdf);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var pdf = await _db.CustomerEmployeePDFs.Where(x => x.EmployeePDFId == id).FirstOrDefaultAsync();

            if (pdf == null) {
                return false;
            }

            var email = patch.Operations.Where(x => x.path == "/email").FirstOrDefault();
            if (email != null) {
                var existing = _db.CustomerEmployeePDFs.Where(x => x.Email.ToLower() == email.value.ToString().ToLower()).FirstOrDefault();

                if (existing != null) {
                    return false;
                }
            }

            _db.Update(pdf);
            patch.ApplyTo(pdf);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<CustomerEmployeePDF> Add(CustomerEmployeePDF item) {
            using var _db = new DB.CPPContext(_options);

            var existing = _db.CustomerEmployeePDFs.Where(x => x.Email.ToLower() == item.Email.ToLower()).FirstOrDefault();

            if (existing != null) {
                return null;
            }

            DB.Entities.CustomerEmployeePDF pdf = new DB.Entities.CustomerEmployeePDF() {
                Name = item.Name,
                Email = item.Email,
                CustomerId = item.CustomerId,
                PDFStates = item.PDFStates,
                PDFStatesSpanish = item.PDFStatesSpanish,
                RenewalDate = item.RenewalDate
            };

            _db.Add(pdf);
            await _db.SaveChangesAsync();

            item.EmployeePDFId = pdf.EmployeePDFId;
            return item;
        }

        public async Task<EmployeePDFUploadResult> ProcessFromUpload(List<EmployeePDFUploadValidated> records, long customerId) {
            using var _db = new DB.CPPContext(_options);
            var results = new EmployeePDFUploadResult();

            var customer = _db.Customers.Where(x => x.CustomerId == customerId).AsNoTracking().FirstOrDefault();


            foreach (var rec in records) {

                if (!string.IsNullOrWhiteSpace(rec.PDFStates)){
                    rec.PDFStates = new string(rec.PDFStates.Where(x => !char.IsWhiteSpace(x)).ToArray());
                }

                if (!string.IsNullOrWhiteSpace(rec.PDFStatesSpanish)){
                    rec.PDFStatesSpanish = new string(rec.PDFStatesSpanish.Where(x => !char.IsWhiteSpace(x)).ToArray());
                }

                if (rec.Action.ToUpper() == "A") {
                    using var _db2 = new DB.CPPContext(_options); 
                    var pdf = _db2.CustomerEmployeePDFs.Where(x => x.Email == rec.Email.ToLower() && x.CustomerId == customer.CustomerId).FirstOrDefault();

                    if (pdf == null) {
                        var newRec = new DB.Entities.CustomerEmployeePDF {
                            CustomerId = customer.CustomerId,
                            Name = rec.Name,
                            Email = rec.Email.ToLower(),
                            PDFStates = rec.PDFStates,
                            PDFStatesSpanish = rec.PDFStatesSpanish,
                            RenewalDate = rec.RenewalDate
                        };


                        _db2.Add(newRec);
                        await _db2.SaveChangesAsync();

                        results.RecordsAdded += 1;
                    };
                }
                else if (rec.Action.ToUpper() == "U") {
                    using var _db2 = new DB.CPPContext(_options); 
                    var pdf = _db2.CustomerEmployeePDFs.Where(x => x.Email == rec.Email.ToLower() && x.CustomerId == customer.CustomerId).FirstOrDefault();

                    if (pdf != null) {
                        pdf.Name = rec.Name;
                        pdf.PDFStates = rec.PDFStates;
                        pdf.PDFStatesSpanish = rec.PDFStatesSpanish;
                        pdf.RenewalDate = rec.RenewalDate;

                        _db2.Update(pdf);
                        await _db2.SaveChangesAsync();

                        results.RecordsUpdated += 1;
                    }
                }
                else if (rec.Action.ToUpper() == "D") {
                    using var _db2 = new DB.CPPContext(_options); 
                    var pdf = _db2.CustomerEmployeePDFs.Where(x => x.Email == rec.Email.ToLower() && x.CustomerId == customer.CustomerId).FirstOrDefault();

                    if (pdf != null) {
                        _db2.Remove(pdf);

                        await _db2.SaveChangesAsync();

                        results.RecordsDeleted += 1;
                    }
                }

            }

            return results;
        }
    }
}
