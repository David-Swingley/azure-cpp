using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.Downloads;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.NetSuite;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("netsuite")]
    [Produces("application/json")]
    [ApiController]
    public class NetSuiteController : ControllerBase
    {
        private const string OrdersFileName = ".Orders.csv";

        private readonly IDataService _data;
        private readonly IDownloadService _downloadService;
        private readonly NetSuiteCsvWriter _csvWriter;

        public NetSuiteController(IDataService data, IDownloadService downloadService, NetSuiteCsvWriter csvWriter)
        {
            _data = data;
            _downloadService = downloadService;
            _csvWriter = csvWriter;
        }

        [HttpPost]
        [Route("files")]
        public async Task<IActionResult> GetNetSuiteFilesAsync([FromBody] NetSuiteFileRequest request)
        {
            List<NetSuiteExportFile> results = new();

            DirectoryInfo source = new(_downloadService.DownloadConfig.Path);

            try
            {
                // Get info of each file into the directory
                foreach (FileInfo fi in source.GetFiles().OrderByDescending(x => x.CreationTime))
                {
                    var returnFile = request.System switch
                    {
                        SourceSystem.Multi when fi.Name.Contains(".Multi") => true,
                        SourceSystem.CPP when !fi.Name.Contains(".Multi") => true,
                        _ => false
                    };

                    if (returnFile)
                    {
                        returnFile = request.IncludedOrderTypes is { Length: > 0 }
                            ? request.IncludedOrderTypes.Any(t => fi.Name.Contains($".{t}", StringComparison.OrdinalIgnoreCase))
                            : NetSuiteOrderExport.OrderTypes.All(t => !fi.Name.Contains($".{t}", StringComparison.OrdinalIgnoreCase));
                    }

                    if (returnFile)
                    {
                        NetSuiteExportFile exportFile = await _data.NetSuite.GetExportFile(fi.Name) ??
                                                        new NetSuiteExportFile
                                                        {
                                                            FileName = fi.Name,
                                                            Created = fi.CreationTime
                                                        };

                        results.Add(exportFile);
                    }
                }
            }
            catch
            {
                // ignored
            }
            
            return Ok(results);
        }

        [HttpPost]
        [Route("files/create")]
        public async Task<IActionResult> CreateNetSuiteFilesAsync([FromBody] NetSuiteFileRequest request)
        {
            List<ShippedOrderType> orderTypes = new();
            if (request.IncludedOrderTypes is { Length: > 0 })
            {
                orderTypes.AddRange(request.IncludedOrderTypes);
            }
            else if (request.ExcludedOrderTypes is { Length: > 0 })
            {
                orderTypes.AddRange(
                    Enum.GetValues<ShippedOrderType>().Where(t => !request.ExcludedOrderTypes.Contains(t))); 
            }

            IList<NetSuiteOrderExportImport> orders =
                await _data.NetSuite.GetOrderDataAsync(request.System, orderTypes.ToArray());
            if (orders.Count == 0)
            {
                return Ok();
            }

            string fileName = DateTime.Now.ToString("yyyyMMddhhmmss") +
                              (request.System == SourceSystem.Multi ? ".Multi" : string.Empty) +
                              (orderTypes.Count == 1 ? $".{orderTypes[0].ToString().ToUpper()}" : string.Empty) +
                              OrdersFileName;
            NetSuiteExportFile file = new()
            {
                FileName = fileName,
                LocationsCount = orders.Count,
                Created = DateTime.Now,
            };

            _csvWriter.CreateNetSuiteOrderExport(orders, Path.Combine(_downloadService.DownloadConfig.Path, file.FileName));

            await _data.NetSuite.LogExportFile(file);

            await _data.NetSuite.ResetNeedsOrderExportRecordsAsync(request.System, orders);

            return Ok();
        }
    }
}
