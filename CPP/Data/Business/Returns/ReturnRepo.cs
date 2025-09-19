using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using System.Dynamic;
using CPP.Data.Business.Uploads;
using System.Security.Cryptography.X509Certificates;

namespace CPP.Data.Business.Returns {
    public class ReturnRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public ReturnRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<Return>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.Returns
                            .Select(x => new Return {
                                ReturnsId = x.ReturnsId,
                                OrderNumber = x.OrderNumber,
                                System = x.System,
                                StatusDate = x.StatusDate,
                                Status = x.Status,
                                Email = x.Email,
                                TrackingNumber = x.TrackingNumber,
                                Company = x.Company,
                                Attention = x.Attention,
                                Address1 = x.Address1,
                                Address2 = x.Address2,
                                City = x.City,
                                State = x.State,
                                Zip = x.Zip,
                                IsProcessed = x.IsProcessed
                            })
                            .OrderByDescending(x => x.StatusDate).ThenBy(x => x.Email)
                            .Where(x => x.StatusDate >= DateTime.Now.AddDays(-180))
                            .AsNoTracking()
                            .ToListAsync();

            return list;
        }



        public async Task<Return> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);

            var item = await _db.Returns
                            .Select(x => new Return {
                                ReturnsId = x.ReturnsId,
                                OrderNumber = x.OrderNumber,
                                System = x.System,
                                StatusDate = x.StatusDate,
                                Status = x.Status,
                                Email = x.Email,
                                TrackingNumber = x.TrackingNumber,
                                Company = x.Company,
                                Attention = x.Attention,
                                Address1 = x.Address1,
                                Address2 = x.Address2,
                                City = x.City,
                                State = x.State,
                                Zip = x.Zip,
                                IsProcessed = x.IsProcessed
                            }).FirstOrDefaultAsync();

            return item;

        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var item = await _db.Returns.Where(x => x.ReturnsId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Remove(item);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var item = await _db.Returns.Where(x => x.ReturnsId == id).FirstOrDefaultAsync();

            if (item == null) {
                return false;
            }

            _db.Update(item);
            patch.ApplyTo(item);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<Return> Add(Return item) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.Return i = new DB.Entities.Return {
                OrderNumber = item.OrderNumber,
                System = item.System,
                StatusDate = item.StatusDate,
                Status = item.Status,
                Email = item.Email,
                TrackingNumber = item.TrackingNumber,
                Company = item.Company,
                Attention = item.Attention,
                Address1 = item.Address1,
                Address2 = item.Address2,
                City = item.City,
                State = item.State,
                Zip = item.Zip,
                IsProcessed = false
            };

            _db.Add(i);
            await _db.SaveChangesAsync();

            item.ReturnsId = i.ReturnsId;
            return item;
        }



        public async Task<ReturnsUploadResult> ProcessFromUpload(List<ReturnsUploadValidated> records) {
            var results = new ReturnsUploadResult();

            foreach (var item in records) {

                using var _db = new DB.CPPContext(_options);

                var system = "";
                var shouldSkip = false;

                if(item.OrderNumber.Length == 6) {
                    system = "CPP";
                }
                else {
                    system = "External";
                }

                if (item.Exception.StartsWith("Your package will arrive later than expected, but is still on its way.") ||
                    item.Exception.StartsWith("Your item arrived at our") ||
                    item.Exception.StartsWith("Your item was delivered") ||
                    item.Exception.StartsWith("Your item has been delivered") ||
                    item.Exception.StartsWith("Your package is moving within the USPS network") || 
                    string.IsNullOrWhiteSpace(item.Exception)) {

                    shouldSkip = true;
                }

                if (!shouldSkip) {
                    //already processed this record?
                    var existing = _db.Returns.Where(x => x.OrderNumber == item.OrderNumber).AsNoTracking().FirstOrDefault();

                    if (existing == null) {  
                        DB.Entities.Return i = new DB.Entities.Return {
                            OrderNumber = item.OrderNumber,
                            System = system,
                            StatusDate = item.DateShipped,
                            Status = Truncate(item.Exception, 255),
                            Email = Truncate(item.Email, 50),
                            TrackingNumber = Truncate(item.TrackingNumber, 50),
                            Company = Truncate(item.Company, 50),
                            Attention = Truncate(item.Attention, 50),
                            Address1 = Truncate(item.Address1, 50),
                            Address2 = Truncate(item.Address2, 50),
                            City = Truncate(item.City, 50),
                            State = Truncate(item.State, 50),
                            Zip = Truncate(item.Zip, 50),
                            IsProcessed = false
                        };

                        _db.Add(i);
                        await _db.SaveChangesAsync();

                        results.RecordsAdded += 1;
                    }
                }
            }

            return results;
        }

        private static String Truncate(String input, int maxLength) {
            if (input.Length > maxLength)
                return input.Substring(0, maxLength);
            return input;
        }
    }
}
