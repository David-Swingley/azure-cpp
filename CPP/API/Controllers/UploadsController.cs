using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.Items;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Uploads;

using CsvHelper;
using CsvHelper.Configuration;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("uploads")]
    [Produces("application/json")]
    [ApiController]
    public class UploadsController : ControllerBase
    {
        private readonly IDataService _db;
        private readonly IUploadService _uploadService;

        public UploadsController(IDataService db, IUploadService uploadService)
        {
            _db = db;
            _uploadService = uploadService;
        }


        [HttpPost]
        [Route("auto-items/validate")]
        public async Task<ActionResult<List<Data.Business.Uploads.AutoItemUploadValidated>>> AutoItemsUploadAsync([FromForm] IFormFile csv) {
            List<Data.Business.Uploads.AutoItemUploadValidated> results = new List<Data.Business.Uploads.AutoItemUploadValidated>();

            if (csv.Length > 0) {

                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, CultureInfo.InvariantCulture);

                var records = import.GetRecords<Data.Business.Uploads.AutoItemUpload>();

                results = records.ToList().ConvertAll(x => new Data.Business.Uploads.AutoItemUploadValidated {
                    Name = x.Name,
                    Description = x.Description,
                    CustomerId = x.CustomerId,
                    State = x.State,
                    ZipCodes = x.ZipCodes,
                    Items = x.Items,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }

                //results = records.ToList();
                //var output = JsonConvert.SerializeObject(list);
            }
            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("auto-items/create")]
        public async Task<ActionResult<AutoItemUploadResult>> AutoItemUploadAsync(List<AutoItemUploadValidated> records) {
            var results = await _db.AutoItems.ProcessFromUpload(records);
            return results;
        }

        [HttpPost]
        [Route("quickbooks/validate")]
        public async Task<ActionResult<List<QuickBooksCustomerValidated>>> QuickBooksCustomersUploadAsync([FromForm] IFormFile csv) {
            var records = new List<QuickBooksCustomerValidated>();

            if (csv.Length > 0) {

                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }
                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                records = import.GetRecords<QuickBooksCustomerValidated>().ToList();

                foreach (var ai in records) {
                    ValidationContext vc = new ValidationContext(ai, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }
            _ = DeleteOldFilesAsync();

            return records;
        }
        
        [HttpPost]
        [Route("quickbooks/notes/validate")]
        public async Task<ActionResult<List<QuickBooksNotesValidated>>> QuickBooksCustomerNotesUploadAsync([FromForm] IFormFile csv) {
            var records = new List<QuickBooksNotesValidated>();

            if (csv.Length > 0) {

                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }
                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);
                import.Context.RegisterClassMap<QuickBooksNotesMap>();

                records = import.GetRecords<QuickBooksNotesValidated>().ToList();

                foreach (var ai in records) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }
            _ = DeleteOldFilesAsync();

            return records;
        }

        [HttpPost]
        [Route("quickbooks/update")]
        public async Task<ActionResult<QuickBooksCustomerResult>> QuickBooksCustomersUpload(List<QuickBooksCustomerValidated> records) {
            var results = await _db.Customers.ProcessQuickBooksUpload(records);

            return results;
        }
        
        [HttpPost]
        [Route("quickbooks/notes/update")]
        public async Task<ActionResult<QuickBooksCustomerResult>> QuickBooksCustomerNotesUpload(List<QuickBooksNotesValidated> records) {
            var results = await _db.Customers.ProcessQuickBooksNotesUpload(records);

            return results;
        }

        [HttpPost]
        [Route("returns/validate")]
        public async Task<ActionResult<List<Data.Business.Uploads.ReturnsUploadValidated>>> ReturnsUploadAsync([FromForm] IFormFile csv) {
            List<Data.Business.Uploads.ReturnsUploadValidated> results = new List<Data.Business.Uploads.ReturnsUploadValidated>();

            if (csv.Length > 0) {

                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, CultureInfo.InvariantCulture);

                var records = import.GetRecords<Data.Business.Uploads.ReturnsUpload>();

                results = records.ToList().ConvertAll(x => new Data.Business.Uploads.ReturnsUploadValidated {
                    OrderNumber = x.OrderNumber,
                    DateShipped = x.DateShipped,
                    Email = x.Email,
                    TrackingNumber = x.TrackingNumber,
                    Company = x.Company,
                    Attention = x.Attention,
                    Address1 = x.Address1,
                    Address2 = x.Address2,
                    City = x.City,
                    State = x.State,
                    Zip = x.Zip,
                    Exception = x.Exception,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }

            }
            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("returns/create")]
        public async Task<ActionResult<ReturnsUploadResult>> ReturnsUploadAsync(List<ReturnsUploadValidated> records) {
            var results = await _db.Returns.ProcessFromUpload(records);

            return results;
        }

        [HttpPost]
        [Route("locations/pricing/create")]
        public async Task<ActionResult<PricingUploadResult>> LocationsPricingUploadAsync(List<ValidationContainer<NetSuiteOrderExportImport>> records)
        {
            var results = await _db.Locations.ProcessPricingFromUpload(records);
            return results;
        }

        [HttpPost]
        [Route("locations/create")]
        public async Task<ActionResult<UploadResult>> LocationsUploadAsync(List<ValidationContainer<NetSuiteOrderExportImport>> records) {
            var results = await _db.Locations.ProcessFromUpload(records);
            return results;
        }

        [HttpPost]
        [Route("locations/{customerId}/validate")]
        public async Task<ActionResult<List<ValidationContainer<NetSuiteOrderExportImport>>>> LocationsUploadAsync([FromRoute] long customerId, [FromForm] IFormFile csv) {
            List<ValidationContainer<NetSuiteOrderExportImport>> results = new();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);
                
                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                import.Context.RegisterClassMap<NetSuiteOrderExportImportMap>();
                
                var records = import.GetRecords<NetSuiteOrderExportImport>();

                results = records.Select(r => new ValidationContainer<NetSuiteOrderExportImport>(r)).ToList();

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai.Data, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    Validator.TryValidateObject(ai.Data, vc, validationResults, true);
                    var isValid = true;
                    var validationMessage = "";
                    
                    foreach (var validationResult in validationResults)
                    {
                        if (customerId == 0 && validationResult.MemberNames.FirstOrDefault() == "CPPCustId") continue;
                        
                        isValid = false;
                        if (string.IsNullOrEmpty(validationMessage))
                        {
                            validationMessage += " ";
                        }
                        validationMessage += validationResult.ErrorMessage;
                    }
                    
                    ai.IsValid = isValid;
                    if (!isValid) {
                        ai.ValidationMessage = validationMessage;
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("multi-order/locations/validate-with-items")]
        public async Task<ActionResult<List<ValidationContainer<MultiOrderLocationsWithItemsUpload>>>> MultiOrderLocationsWithItemsUploadAsync([FromForm] IFormFile csv, [FromForm]string? defaultShippingMethod) {
            var results = new List<ValidationContainer<MultiOrderLocationsWithItemsUpload>>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                import.Context.RegisterClassMap<NetSuiteOrderExportMap<MultiOrderLocationsWithItemsUpload>>();
                
                var records = import.GetRecords<MultiOrderLocationsWithItemsUpload>();

                results = records.Select(r => new ValidationContainer<MultiOrderLocationsWithItemsUpload>(r)).ToList();
                
                results.ForEach(x => x.Data.ShipMethod = defaultShippingMethod);

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai.Data, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    Validator.TryValidateObject(ai.Data, vc, validationResults, true);

                    var isValid = true;
                    var validationMessage = "";
                    
                    foreach (var validationResult in validationResults)
                    {
                        isValid = false;
                        validationMessage += validationResult.ErrorMessage + " ";
                    }
                    
                    ai.IsValid = isValid;
                    if (!isValid) {
                        ai.ValidationMessage = validationMessage;
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("billing/validate")]
        public async Task<ActionResult<List<CATaxWithItemsUploadValidated>>> CATaxWithItemsUploadAsync([FromForm] IFormFile csv) {
            List<CATaxWithItemsUploadValidated> results = new List<CATaxWithItemsUploadValidated>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                import.Context.RegisterClassMap<CATaxWithItemsUploadCSVMap>();

                var records = import.GetRecords<CATaxWithItemsUpload>();

                results = records.ToList().ConvertAll(x => new CATaxWithItemsUploadValidated {
                    Name = x.Name,
                    Attention = x.Attention,
                    Address1 = x.Address1,
                    Address2 = x.Address2,
                    City = x.City,
                    State = x.State,
                    Zip = x.Zip,
                    Qty1 = x.Qty1,
                    Item1 = x.Item1,
                    Desc1 = x.Desc1,
                    Price1 = x.Price1,
                    Qty2 = x.Qty2,
                    Item2 = x.Item2,
                    Desc2 = x.Desc2,
                    Price2 = x.Price2,
                    Qty3 = x.Qty3,
                    Item3 = x.Item3,
                    Desc3 = x.Desc3,
                    Price3 = x.Price3,
                    Qty4 = x.Qty4,
                    Item4 = x.Item4,
                    Desc4 = x.Desc4,
                    Price4 = x.Price4,
                    Qty5 = x.Qty5,
                    Item5 = x.Item5,
                    Desc5 = x.Desc5,
                    Price5 = x.Price5,
                    Qty6 = x.Qty6,
                    Item6 = x.Item6,
                    Desc6 = x.Desc6,
                    Price6 = x.Price6,
                    Qty7 = x.Qty7,
                    Item7 = x.Item7,
                    Desc7 = x.Desc7,
                    Price7 = x.Price7,
                    Qty8 = x.Qty8,
                    Item8 = x.Item8,
                    Desc8 = x.Desc8,
                    Price8 = x.Price8,
                    Qty9 = x.Qty9,
                    Item9 = x.Item9,
                    Desc9 = x.Desc9,
                    Price9 = x.Price9,
                    Qty10 = x.Qty10,
                    Item10 = x.Item10,
                    Desc10 = x.Desc10,
                    Price10 = x.Price10,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }


        [HttpPost]
        [Route("sales/item-counts/validate")]
        public async Task<ActionResult<List<SalesItemsUploadValidated>>> SalesItemsUploadAsync([FromForm] IFormFile csv) {
            List<SalesItemsUploadValidated> results = new List<SalesItemsUploadValidated>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                import.Context.RegisterClassMap<SalesItemsUploadCSVMap>();

                var records = import.GetRecords<SalesItemsUpload>();

                results = records.ToList().ConvertAll(x => new SalesItemsUploadValidated {
                    Name = x.Name,
                    Attention = x.Attention,
                    Address1 = x.Address1,
                    Address2 = x.Address2,
                    City = x.City,
                    State = x.State,
                    Zip = x.Zip,
                    Qty1 = x.Qty1,
                    Item1 = x.Item1,
                    Desc1 = x.Desc1,
                    Price1 = x.Price1,
                    Qty2 = x.Qty2,
                    Item2 = x.Item2,
                    Desc2 = x.Desc2,
                    Price2 = x.Price2,
                    Qty3 = x.Qty3,
                    Item3 = x.Item3,
                    Desc3 = x.Desc3,
                    Price3 = x.Price3,
                    Qty4 = x.Qty4,
                    Item4 = x.Item4,
                    Desc4 = x.Desc4,
                    Price4 = x.Price4,
                    Qty5 = x.Qty5,
                    Item5 = x.Item5,
                    Desc5 = x.Desc5,
                    Price5 = x.Price5,
                    Qty6 = x.Qty6,
                    Item6 = x.Item6,
                    Desc6 = x.Desc6,
                    Price6 = x.Price6,
                    Qty7 = x.Qty7,
                    Item7 = x.Item7,
                    Desc7 = x.Desc7,
                    Price7 = x.Price7,
                    Qty8 = x.Qty8,
                    Item8 = x.Item8,
                    Desc8 = x.Desc8,
                    Price8 = x.Price8,
                    Qty9 = x.Qty9,
                    Item9 = x.Item9,
                    Desc9 = x.Desc9,
                    Price9 = x.Price9,
                    Qty10 = x.Qty10,
                    Item10 = x.Item10,
                    Desc10 = x.Desc10,
                    Price10 = x.Price10,
                    Item11 = x.Item11,
                    Desc11 = x.Desc11,
                    Qty11 = x.Qty11,
                    Price11 = x.Price11,
                    Item12 = x.Item12,
                    Desc12 = x.Desc12,
                    Qty12 = x.Qty12,
                    Price12 = x.Price12,
                    Item13 = x.Item13,
                    Desc13 = x.Desc13,
                    Qty13 = x.Qty13,
                    Price13 = x.Price13,
                    Item14 = x.Item14,
                    Desc14 = x.Desc14,
                    Qty14 = x.Qty14,
                    Price14 = x.Price14,
                    Item15 = x.Item15,
                    Desc15 = x.Desc15,
                    Qty15 = x.Qty15,
                    Price15 = x.Price15,
                    Item16 = x.Item16,
                    Desc16 = x.Desc16,
                    Qty16 = x.Qty16,
                    Price16 = x.Price16,
                    Item17 = x.Item17,
                    Desc17 = x.Desc17,
                    Qty17 = x.Qty17,
                    Price17 = x.Price17,
                    Item18 = x.Item18,
                    Desc18 = x.Desc18,
                    Qty18 = x.Qty18,
                    Price18 = x.Price18,
                    Item19 = x.Item19,
                    Desc19 = x.Desc19,
                    Qty19 = x.Qty19,
                    Price19 = x.Price19,
                    Item20 = x.Item20,
                    Desc20 = x.Desc20,
                    Qty20 = x.Qty20,
                    Price20 = x.Price20,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }


        [HttpPost]
        [Route("employee-pdfs/{customerId}/create")]
        public async Task<ActionResult<EmployeePDFUploadResult>> EmployeePDFUploadAsync([FromRoute] long customerId, List<EmployeePDFUploadValidated> records) {
            var results = await _db.EmployeePDFs.ProcessFromUpload(records, customerId);
            return results;
        }

        [HttpPost]
        [Route("employee-pdfs/{customerId}/validate")]
        public async Task<ActionResult<List<Data.Business.Uploads.EmployeePDFUploadValidated>>> EmployeePDFUploadAsync([FromRoute] long customerId, [FromForm] IFormFile csv) {
            List<Data.Business.Uploads.EmployeePDFUploadValidated> results = new List<Data.Business.Uploads.EmployeePDFUploadValidated>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, CultureInfo.InvariantCulture);

                import.Context.RegisterClassMap<Data.Business.Uploads.EmployeePDFUploadCSVMap>();
                //import.Configuration.HeaderValidated = null;

                var records = import.GetRecords<Data.Business.Uploads.EmployeePDFUpload>();

                results = records.ToList().ConvertAll(x => new Data.Business.Uploads.EmployeePDFUploadValidated {
                    Action = x.Action,
                    CustomerId = customerId,
                    Name = x.Name,
                    Email = x.Email,
                    PDFStates = x.PDFStates,
                    PDFStatesSpanish = x.PDFStatesSpanish,
                    RenewalDate = x.RenewalDate,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }
        
        [HttpPost]
        [Route("multi-customer/create")]
        public async Task<ActionResult<UploadResult>> MultiCustomerUpload(List<ValidationContainer<NetSuiteOrderExportImport>> records) {
            var results = await _db.Locations.ProcessMultiFromUpload(records);
            return results;
        }

        [HttpPost]
        [Route("multi-customer/validate")]
        public async Task<ActionResult<List<ValidationContainer<NetSuiteOrderExportImport>>>> MultiCustomerValidate([FromForm] IFormFile csv) {
            var results = new List<ValidationContainer<NetSuiteOrderExportImport>>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);
                
                import.Context.RegisterClassMap<NetSuiteOrderExportImportMap>();
                
                var records = import.GetRecords<NetSuiteOrderExportImport>();
                results = records.Select(r => new ValidationContainer<NetSuiteOrderExportImport>(r)).ToList();

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai.Data, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    var isValid = Validator.TryValidateObject(ai.Data, vc, validationResults, true);

                    // Add property list filtering to skip validation on certain properties if needed
                    ai.IsValid = isValid;
                    if (!isValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("pricing/validate")]
        public async Task<ActionResult<List<PricingUploadValidated>>> PricingUploadAsync([FromForm] IFormFile csv)
        {
            List<PricingUploadValidated> results = new();

            if (csv.Length > 0)
            {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await csv.CopyToAsync(stream);
                }

                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, CultureInfo.InvariantCulture);

                var records = import.GetRecords<PricingUpload>();

                results = records.ToList().ConvertAll(x => new PricingUploadValidated
                {
                    CustomerId = x.CustomerId,
                    Fed1yr = x.Fed1yr,
                    Cpp501yr = x.Cpp501yr,
                    Cpp601yr = x.Cpp601yr,
                    Cpp801yr = x.Cpp801yr,
                    Fed2yr = x.Fed2yr,
                    Cpp502yr = x.Cpp502yr,
                    Cpp602yr = x.Cpp602yr,
                    Cpp802yr = x.Cpp802yr,
                    Fed3yr = x.Fed3yr,
                    Cpp503yr = x.Cpp503yr,
                    Cpp603yr = x.Cpp603yr,
                    Cpp803yr = x.Cpp803yr,
                    NewOrderShippingCost = x.NewOrderShippingCost,
                    ReplacementShippingCost = x.ReplacementShippingCost,
                    Preorder = x.Preorder,
                    PreOrderShippingCost = x.PreOrderShippingCost,
                    CanadianShippingCost = x.CanadianShippingCost,
                    Replacement50 = x.Replacement50,
                    IsValid = false,
                    ValidationMessage = ""
                });

                foreach (var ai in results)
                {
                    ValidationContext vc = new ValidationContext(ai);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid)
                    {
                        ai.ValidationMessage = string.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();

            return results;
        }

        [HttpPost]
        [Route("pricing/create")]
        public async Task<ActionResult<PricingUploadResult>> PricingUploadAsync(List<PricingUploadValidated> records)
        {
            var results = await _db.Pricing.ProcessFromUpload(records);
            return results;
        }

        private string GetUniqueFileName(string fileName) {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                      + "_"
                      + Guid.NewGuid().ToString().Substring(0, 4)
                      + Path.GetExtension(fileName);
        }


        private async Task<bool> DeleteOldFilesAsync() {
            DirectoryInfo source = new DirectoryInfo(_uploadService.UploadConfig.Path);
            var thirtyDaysAgo = DateTime.Now - new TimeSpan(30, 0, 0, 0);

            try {
                // Get info of each file into the directory
                foreach (FileInfo fi in source.GetFiles()) {
                    if (fi.CreationTime < thirtyDaysAgo) {
                        fi.Delete();
                    }
                }
            }
            catch (Exception) { }

            return true;
        }

        [HttpPost]
        [Route("customers/validate")]
        public async Task<ActionResult<List<ValidationContainer<CustomerUpload>>>> CustomersValidate([FromForm] IFormFile csv)
        {
            var results = new List<ValidationContainer<CustomerUpload>>();

            if (csv.Length > 0) {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath)) {
                    await csv.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);
                
                import.Context.RegisterClassMap<CustomerUploadMap>();
                
                var records = import.GetRecords<CustomerUpload>();
                results = records.Select(r => new ValidationContainer<CustomerUpload>(r)).ToList();

                foreach (var ai in results) {
                    ValidationContext vc = new ValidationContext(ai.Data, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    var isValid = Validator.TryValidateObject(ai.Data, vc, validationResults, true);

                    // Add property list filtering to skip validation on certain properties if needed
                    ai.IsValid = isValid;
                    if (!isValid) {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }

            _ = DeleteOldFilesAsync();
            return results;
        }
        
        [HttpPost]
        [Route("customers/create")]
        public async Task<ActionResult<UploadResult>> CustomersUpload(List<ValidationContainer<CustomerUpload>> records)
        {
            var results = await _db.Customers.ProcessFromUpload(records);
            
            return results;
        }

        [HttpPost]
        [Route("sales/auto-items-spreadsheet/validate")]
        public async Task<IActionResult> AutoItemsSpreadsheetValidate(
            [FromForm] IFormFile file,
            [FromForm] long? customerId)
        {
            List<NetSuiteOrderExport> results = new();
            var returnFile = false;

            if (file.Length > 0)
            {
                var uniqueFileName = GetUniqueFileName(file.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await file.CopyToAsync(stream);
                }

                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                import.Context.RegisterClassMap<NetSuiteOrderExportMap<NetSuiteOrderExport>>();

                var records = import.GetRecords<NetSuiteOrderExport>();

                foreach (NetSuiteOrderExport record in records)
                {
                    List<NetSuiteOrderItemExport> existingItems = record.Items.Values.ToList();
                    List<Item> items = await _db.AutoItems.GetItems(record.State, record.Zip, customerId);

                    foreach (Item item in items)
                    {
                        var existingItem = existingItems.FirstOrDefault(i => i.Item == item.Name);
                        if (existingItem != null)
                        {
                            continue;
                        }

                        returnFile = true;

                        record.Items.Add(record.Items.Count + 1, new NetSuiteOrderItemExport
                        {
                            Qty = 1,
                            Item = item.Name,
                            Desc = item.FriendlyDescription ?? item.Description,
                            Price = item.DefaultPrice.GetValueOrDefault(decimal.Zero),
                        });
                    }

                    results.Add(record);
                }
            }

            _ = DeleteOldFilesAsync();

            if (returnFile)
            {
                var stream = new MemoryStream();
                await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
                {
                    var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);

                    csv.Context.RegisterClassMap<NetSuiteOrderExportMap<NetSuiteOrderExport>>();

                    await csv.WriteRecordsAsync(results);
                }

                stream.Position = 0; //reset stream

                return File(stream, "text/csv", $"{file.FileName}_Updated.csv");
            }

            return NoContent();
        }

        [HttpPost]
        [Route("address-groups/emails/validate")]
        public async Task<ActionResult<List<AddressGroupEmailsUploadValidated>>> AddressGroupEmailsUploadAsync([FromForm] IFormFile csv)
        {
            var records = new List<AddressGroupEmailsUploadValidated>();

            if (csv.Length > 0)
            {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await csv.CopyToAsync(stream);
                }
                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                records = import.GetRecords<AddressGroupEmailsUploadValidated>().ToList();

                foreach (var ai in records)
                {
                    ValidationContext vc = new ValidationContext(ai, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid)
                    {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }
            _ = DeleteOldFilesAsync();

            return records;
        }

        [HttpPost]
        [Route("address-groups/emails/update")]
        public async Task<ActionResult<AddressGroupEmailsUploadResult>> AddressGroupEmailsUpload(List<AddressGroupEmailsUploadValidated> records)
        {
            var results = await _db.AddressGroups.ProcessEmailsFromUpload(records);

            return results;
        }

        [HttpPost]
        [Route("locations/emails/validate")]
        public async Task<ActionResult<List<LocationEmailsUploadValidated>>> LocationEmailsUploadAsync([FromForm] IFormFile csv)
        {
            var records = new List<LocationEmailsUploadValidated>();

            if (csv.Length > 0)
            {
                var uniqueFileName = GetUniqueFileName(csv.FileName);
                var filePath = Path.Combine(_uploadService.UploadConfig.Path, uniqueFileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await csv.CopyToAsync(stream);
                }
                var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };
                using var reader = new StreamReader(filePath);
                using var import = new CsvReader(reader, configuration);

                records = import.GetRecords<LocationEmailsUploadValidated>().ToList();

                foreach (var ai in records)
                {
                    ValidationContext vc = new ValidationContext(ai, serviceProvider: HttpContext.RequestServices, items: null);
                    ICollection<ValidationResult> validationResults = new List<ValidationResult>();

                    ai.IsValid = Validator.TryValidateObject(ai, vc, validationResults, true);

                    if (!ai.IsValid)
                    {
                        ai.ValidationMessage = String.Join(", ", validationResults.Select(x => x.ErrorMessage).ToArray());
                    }
                }
            }
            _ = DeleteOldFilesAsync();

            return records;
        }

        [HttpPost]
        [Route("locations/emails/update")]
        public async Task<ActionResult<LocationEmailsUploadResult>> LocationEmailsUpload(List<LocationEmailsUploadValidated> records)
        {
            var results = await _db.Locations.ProcessEmailsFromUpload(records);

            return results;
        }
    }
}
