using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Exports;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Sales;
using CPP.Data.Business.ShipmentQueues;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.Uploads;

using CsvHelper;
using CsvHelper.Configuration;

using Microsoft.AspNetCore.Mvc;

using Newtonsoft.Json;

using MultiOrder = CPP.Data.Business.MultiOrder;
using ShippedOrders = CPP.Data.Business.ShippedOrders;

namespace CPP.API.Controllers
{
    [Route("exports")]
    [Produces("application/json")]
    [ApiController]
    public class ExportsController : ControllerBase
    {
        private readonly IDataService _data;
        private readonly IPDFService _pdfService;
        private readonly NetSuiteMapper _netSuiteMapper;

        public ExportsController(
            IDataService data,
            IPDFService pdfService,
            NetSuiteMapper netSuiteMapper
        )
        {
            _data = data;
            _pdfService = pdfService;
            _netSuiteMapper = netSuiteMapper;
        }

        [HttpGet]
        [Route("account-summary/{customerId}")]
        public async Task<FileResult> AccountSummary([FromRoute] long customerId)
        {
            var data = await _data.Customers.AccountSummary(customerId);

            return await GetCsvFile<AccountSummary, AccountSummaryCSVMap>(data, "AccountSummary.csv");
        }

        [HttpPost]
        [Route("fulfill-{actionType}")]
        public async Task<FileResult> FulfillOrders(
            [FromRoute] string actionType,
            [FromForm] string locationIds)
        {
            return actionType switch
            {
                "orders" => await LocationList(0, "fulfill", locationIds),
                "replacements" => await ReplacementList(locationIds),
                "renewals" => await FulfillmentList(locationIds, "RenewalsList.csv"),
                _ => throw new NotSupportedException(nameof(actionType))
            };
        }

        [HttpPost]
        [Route("bulk-edit")]
        public async Task<FileResult> BulkEdit([FromForm] string locationIds)
        {
            return await LocationList(0, "bulk-edit", locationIds);
        }

        [HttpGet]
        [Route("renewal-report/{customerId}/{startDate}/{endDate}/{salesRep?}/")]
        public async Task<FileResult> RenewalReport([FromRoute] long customerId, DateTime startDate, DateTime endDate,
            string salesRep = "")
        {
            var request = new RenewalReportRequest
            {
                CustomerId = customerId,
                SalesRep = salesRep,
                ExpirationStartDate = startDate,
                ExpirationEndDate = endDate,
            };

            var data = await _data.Pricing.GetRenewalReportAsync(request);

            return await GetCsvFile<RenewalReportItem, RenewalReportCSVMap>(data, "RenewalReport.csv");
        }
        
        [HttpGet]
        [Route("price-change-report")]
        public async Task<FileResult> PriceChangeReport([FromQuery]PriceChangeReportRequest request)
        {
            var data = await _data.Pricing.GetPriceChangeReportAsync(request);

            return await GetCsvFile<PriceChangeReportItem, PriceChangeReportMap>(data, "PriceChangeReport.csv");
        }

        [HttpGet]
        [Route("print-counts/{selectedType}/{selectedId}")]
        public async Task<FileResult> PrintCounts([FromRoute] sbyte selectedType, long selectedId)
        {
            PrintCountRequest request = new()
            {
                Id = selectedId,
                Type = selectedType
            };
            List<PrintCountItem> data = await _data.Shipments.GetPrintCountsAsync(request);

            return await GetCsvFile<PrintCountItem, PrintCountItemCSVMap>(data, "PrintCounts.csv");
        }

        [HttpGet]
        [Route("email-lists/{selectedType}/{selectedId}")]
        public async Task<FileResult> EmailLists([FromRoute] sbyte selectedType, long selectedId)
        {
            var request = new PrintCountRequest
            {
                Id = selectedId,
                Type = selectedType
            };

            var data = await _data.Shipments.GetEmailCountsAsync(request);

            return await GetCsvFile<EmailListItem, EmailListCSVMap>(data, "EmailList.csv");
        }

        [HttpPost]
        [Route("locations-list-with-customer")]
        public async Task<FileResult> LocationListWithCustomer(
            [FromForm] string locationIds = "")
        {
            var data =
                await _data.Customers.GetSpecificLocationsByIdWithItemsAsync(locationIds);

            var mapped = (await _netSuiteMapper.Map<NetSuiteOrderExportImport>(data)).ToList();

            return await GetCsvFile<NetSuiteOrderExportImport, NetSuiteOrderExportImportMap>(mapped, "LocationsList.csv");
        }

        [HttpGet]
        [Route("locations-list-{listType}/{customerId}")]
        public async Task<FileResult> LocationList(
            [FromRoute] long customerId,
            [FromRoute] string listType,
            string selectedIds = "",
            bool exportEmails = false)
        {
            var data = new List<Data.DB.Entities.Location>();

            switch (listType)
            {
                case "verify":
                    data = await _data.Customers.GetShipmentQueueByIdWithItemsAsync(customerId);
                    break;
                case "renewals":
                    data = await _data.Customers.GetUpcomingRenewalsByIdWithItemsAsync(customerId);
                    break;
                case "fulfill":
                case "bulk-edit":
                    data = await _data.Customers.GetSpecificLocationsByIdWithItemsAsync(selectedIds);
                    break;
                default:
                {
                    List<byte> statuses = new();

                    var listTypes = listType.Split("-", StringSplitOptions.RemoveEmptyEntries).ToList();
                    foreach (string type in listTypes)
                    {
                        switch (type)
                        {
                            case "active":
                                statuses.Add(2);
                                break;
                            case "new":
                                statuses.Add(1);
                                break;
                            case "inactive":
                                statuses.Add(0);
                                break;
                            case "didnotrenew":
                                statuses.Add(3);
                                break;
                            case "all":
                                statuses.Add(10);
                                break;
                        }
                    }

                    if (statuses.Count > 0)
                    {
                        data = await _data.Customers.GetLocationsByIdWithItemsAsync(customerId, statuses.ToArray());
                    }

                    break;
                }
            }

            if (exportEmails)
            {
                return await GetCsvFile<Data.DB.Entities.Location, LocationEmailsCSVMap>(data, "LocationsEmails.csv");
            }

            var mapped = (await _netSuiteMapper.Map<NetSuiteOrderExportImport>(data)).ToList();

            return await GetCsvFile<NetSuiteOrderExportImport, NetSuiteOrderExportImportMap>(mapped, "LocationsList.csv");
        }

        private async Task<FileResult> ReplacementList(string selectedIds = "")
        {
            List<INetSuiteOrder> data =
                (await _data.Locations.SearchReplacementOrdersAsync(orderIds: selectedIds)).Cast<INetSuiteOrder>().ToList();

            var mapped = (await _netSuiteMapper.Map<NetSuiteOrderExport>(data)).ToList();

            return await GetCsvFile<NetSuiteOrderExport, NetSuiteOrderExportMap<NetSuiteOrderExport>>(mapped, "ReplacementsList.csv");
        }

        private async Task<FileResult> FulfillmentList(string selectedIds = "", string fileName = "FulfillmentList.csv")
        {
            List<INetSuiteOrder> data =
                (await _data.Locations.SearchFulfillmentOrdersAsync(orderIds: selectedIds)).Cast<INetSuiteOrder>().ToList();

            var mapped = (await _netSuiteMapper.Map<NetSuiteOrderExport>(data)).ToList();

            return await GetCsvFile<NetSuiteOrderExport, NetSuiteOrderExportMap<NetSuiteOrderExport>>(mapped, fileName ?? "FulfillmentList.csv");
        }

        //[HttpGet]
        //[Route("locations-with-pricing/{customerId}")]
        //public async Task<FileResult> LocationsWithPricingList([FromRoute] long customerId) {
        //    var data = await _data.Customers.GetLocationsByIdWithItemsAsync(customerId, 2);
        //    var pricing = await _data.Customers.GetPricingByIdAsync(customerId);

        //    var mapped = LocationExporter.MapLocationsToCSV(data);
        //    mapped = LocationExporter.MapPricingToCSV(mapped, pricing);

        //    var stream = new MemoryStream();
        //    using (var writeFile = new StreamWriter(stream, leaveOpen: true)) {
        //        var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
        //        csv.Context.RegisterClassMap<LocationListWithPricingCSVMap>();
        //        csv.WriteRecords(mapped);
        //    }
        //    stream.Position = 0; //reset stream

        //    return File(stream, "text/csv", "LocationsList.csv");
        //}

        [HttpGet]
        [Route("employee-pdf/{customerId}")]
        public async Task<FileResult> EmployeePDFList([FromRoute] long customerId)
        {
            var data = await _data.Customers.GetEmployeePDFsByIdAsync(customerId);

            var mapped = EmployeePDFExporter.MapListToCSV(data);

            return await GetCsvFile<EmployeePDFListCSV, EmployeePDFListCSVMap>(mapped, "EmployeeList.csv");
        }

        [HttpGet]
        [Route("shipment-history/{customerId}")]
        public async Task<FileResult> ShipmentHistory(
            [FromRoute] long customerId,
            [FromQuery] string selectedLocationIds = "",
            [FromQuery] string selectedOrderIds = "")
        {
            var data = await _data.Customers.GetShippedOrdersByIdAsync(
                customerId,
                selectedLocationIds,
                selectedOrderIds);

            return await GetCsvFile<ShippedOrders.ShippedOrder, ShippedOrderCSVMap>(data, "ShipmentHistory.csv");
        }

        [HttpGet]
        [Route("address-groups/{customerId}")]
        public async Task<FileResult> AddressGroups([FromRoute] long customerId)
        {
            var data = await _data.AddressGroups.ListByCustomerIdAsync(customerId);

            return await GetCsvFile<AddressGroup, AddressGroupCSVMap>(data, "AddressGroups.csv");
        }

        [HttpPost]
        [Route("shipped-orders")]
        public async Task<FileResult> ShippedOrders([FromForm] string orderIds)
        {
            var data = await _data.ShippedOrders.GetShippedOrdersByIdWithItemsAsync(orderIds);

            return await GetCsvFile<ShippedOrders.ShipStationImport, ShipStationImportCSVMap>(data, "ShippedOrders.csv");
        }

        [HttpPost]
        [Route("shipment-queue")]
        public async Task<FileResult> ShipmentQueue()
        {
            var data = await _data.ShipmentQueues.ListAsync();

            return await GetCsvFile<ShipmentQueueItem, ShipmentQueueCSVMap>(data, "ShipmentQueue.csv");
        }

        [HttpPost]
        [Route("locations/billing-count")]
        public async Task<FileResult> LocationsUploadAsync([FromForm] string records)
        {
            var result = JsonConvert.DeserializeObject<List<ValidationContainer<NetSuiteOrderExportImport>>>(records);

            var stream = new MemoryStream();
            await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
            {
                var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                csv.Context.RegisterClassMap<UploadCountItemCSVMap>();

                var adds = await _data.Locations.CountUpload(result, 1);

                csv.WriteField("New Plans");
                csv.NextRecord();
                csv.WriteRecords(adds);

                csv.NextRecord();
                csv.NextRecord();

                csv.WriteField("Renewals");
                csv.NextRecord();
                csv.WriteHeader<PrintCountItem>();
                csv.NextRecord();

                var updates = await _data.Locations.CountUpload(result, 2);

                csv.WriteRecords(updates);
            }
            stream.Position = 0; //reset stream
            return File(stream, "text/csv", "BillingCounts.csv");
        }


        [HttpGet]
        [Route("multi-order/{orderId}")]
        public async Task<FileResult> Order([FromRoute] long orderId)
        {
            var data = await _data.NetSuite.GetMultiOrderOrderDataByIdAsync(orderId);

            return await GetCsvFile<NetSuiteOrderExportImport, NetSuiteOrderExportImportMap>(data.ToList(), "Order.csv");
        }


        [HttpGet]
        [Route("multi-order/{orderId}/count")]
        public async Task<FileResult> OrderItemCount([FromRoute] long orderId)
        {
            var data = await _data.MultiOrders.GetPrintCountsByIdAsync(orderId);

            return await GetCsvFile<PrintCountItem, MultiPrintCountItemCSVMap>(data, "ItemCounts.csv");
        }

        [HttpPost]
        [Route("multi-order/shipped")]
        public async Task<FileResult> MultiOrderShipped([FromForm] string locationIds)
        {
            var data = await _data.MultiOrders.GetShippedOrdersByLocationIdsAsync(locationIds);

            return await GetCsvFile<MultiOrder.ShippedOrder, MultiOrderShippedOrderCSVMap>(data, "ShippedOrders.csv");
        }

        [HttpPost]
        [Route("billing/ca-tax")]
        public async Task<FileResult> CATaxUpload([FromForm] string records)
        {
            var result = JsonConvert.DeserializeObject<List<CATaxWithItemsUploadValidated>>(records);

            var stream = new MemoryStream();
            await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
            {
                var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                csv.Context.RegisterClassMap<CATaxCountCSVMap>();

                var catax = await _data.Billing.CountCATaxRecords(result);
                csv.WriteRecords(catax);
            }
            stream.Position = 0; //reset stream
            return File(stream, "text/csv", "CATaxCalc.csv");
        }


        [HttpPost]
        [Route("sales/item-counts")]
        public async Task<FileResult> SalesItemCountsUploadAsync([FromForm] string records)
        {
            var result = JsonConvert.DeserializeObject<List<SalesItemsUploadValidated>>(records);

            var stream = new MemoryStream();
            await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
            {
                var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                csv.Context.RegisterClassMap<UploadCountItemCSVMap>();

                var counts = await _data.Locations.CountSalesItems(result, 1);

                csv.WriteField("Item Counts");
                csv.NextRecord();
                csv.WriteRecords(counts);

                csv.NextRecord();
                csv.NextRecord();

                csv.WriteField("CA Address Items");
                csv.NextRecord();
                csv.WriteHeader<PrintCountItem>();
                csv.NextRecord();

                var caCounts = await _data.Locations.CountSalesItems(result, 2);

                csv.WriteRecords(caCounts);
            }
            stream.Position = 0; //reset stream
            return File(stream, "text/csv", "SalesItemCounts.csv");
        }

        [HttpGet]
        [Route("generate-quote-ondemand/{customerId}")]
        public async Task<FileResult> GenerateQuoteOnDemand([FromRoute] long customerId)
        {
            var data = await _data.Customers.GetInvoiceData(customerId, false, DateTime.Now, DateTime.Now.AddDays(30));

            var pdf = await _pdfService.GenerateInvoice("/cpp/invoice/invoice", data);

            return File(pdf, "application/pdf", "Quote.pdf");
        }

        [HttpGet]
        [Route("generate-invoice-ondemand/{customerId}")]
        public async Task<FileResult> GenerateInvoiceOnDemand([FromRoute] long customerId)
        {
            var data = await _data.Customers.GetInvoiceData(customerId, true, DateTime.Now.AddDays(-30), DateTime.Now);

            var pdf = await _pdfService.GenerateInvoice("/cpp/invoice/invoice", data);

            return File(pdf, "application/pdf", "Invoice.pdf");
        }

        [HttpGet]
        [Route("shipments/{shipmentId}/email-results")]
        public async Task<FileResult> ExportShipmentEmailResults([FromRoute] long shipmentId)
        {
            Shipment shipment = await _data.Shipments.GetByIdAsync(shipmentId);
            var data = shipment.EmailSentToList
                .Select(e => new
                {
                    Email = e,
                    Result = "Success"
                })
                .Union(
                    shipment.EmailSentToFailedList.Select(e => new
                    {
                        Email = e,
                        Result = "Fail"
                    }));

            MemoryStream stream = new();
            await using (StreamWriter writeFile = new(stream, leaveOpen: true))
            {
                CsvWriter csv = new(writeFile, CultureInfo.InvariantCulture, true);

                csv.WriteRecords(data);
            }
            stream.Position = 0; //reset stream

            return File(stream, "text/csv", $"ShipmentEmailResults_{shipment.ShipmentId}.csv");
        }

        [HttpPost]
        [Route("customers")]
        public async Task<FileResult> Customers([FromForm] string customerIds)
        {
            var data = await _data.Customers.GetCustomersById(customerIds);

            return await GetCsvFile<CustomerSearchResponse, CustomerSearchResponseCSVMap>(data, "Customers.csv");
        }

        private async Task<FileResult> GetCsvFile<T, TMap>(List<T> mapped, string fileName)
            where T : class
            where TMap : ClassMap
        {
            var stream = new MemoryStream();
            await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
            {
                var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);

                csv.Context.RegisterClassMap<TMap>();

                csv.WriteRecords(mapped);
            }

            stream.Position = 0; //reset stream

            return File(stream, "text/csv", fileName);
        }
    }
}
