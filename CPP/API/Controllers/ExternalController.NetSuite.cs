using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using CPP.API.Filters.NetSuite;
using CPP.API.Queries;
using CPP.Data.NetSuite;

using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;

namespace CPP.API.Controllers
{
    public partial class ExternalController
    {
        [Route("netsuite/tracking")]
        [HttpPatch]
        [ValidateNetSuiteHmac(Order = 0)]
        public async Task<IActionResult> UpdateTracking(NetSuiteTrackingRequest request)
        {
            _logger.LogDebug(JsonConvert.SerializeObject(request));

            if (!Enum.TryParse<SourceSystem>(request.SourceSystem, false, out var sourceSystem))
            {
                return BadRequest(nameof(request.SourceSystem));
            }
            if (request.TrackingInfo == null)
            {
                return BadRequest(nameof(request.TrackingInfo) + " is invalid");
            }
            
            var orders = _db.GetOrderRepo(sourceSystem);
            var status = new NetSuiteExternalApiResponse();
            foreach (var tracking in request.TrackingInfo)
            {
                if (tracking.TrackingNumber.IsNullOrEmpty())
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = nameof(tracking.TrackingNumber) + " is missing"
                    });

                    continue;
                }
                if (tracking.OrderId <= 0)
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = nameof(tracking.OrderId) + " is missing"
                    });

                    continue;
                }
                if (!(await orders.OrderExists(tracking.OrderId)))
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = "Order with id " + tracking.OrderId + " not found"
                    });
                    
                    continue;
                }

                try
                {
                    await orders.UpdateTrackingNumbersByOrderId(tracking.OrderId, tracking.TrackingNumber);
                    
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = true,
                    });
                }
                catch
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = "Failed to update tracking number for order with id " + tracking.OrderId
                    });
                }
            }
            if (status.Status.Any(x => !x.Success))
            {
                return BadRequest(status);
            }

            return Ok(status);
        }

        [Route("netsuite/invoice")]
        [HttpPatch]
        [ValidateNetSuiteHmac(Order = 0)]
        public async Task<IActionResult> UpdateInvoice(NetSuiteInvoiceRequest request)
        {
            _logger.LogDebug(JsonConvert.SerializeObject(request));

            if (!Enum.TryParse<SourceSystem>(request.SourceSystem, false, out var sourceSystem))
            {
                return BadRequest(nameof(request.SourceSystem));
            }
            if (request.InvoiceInfo == null)
            {
                return BadRequest(nameof(request.InvoiceInfo) + " is invalid");
            }

            var order = _db.GetOrderRepo(sourceSystem);
            var status = new NetSuiteExternalApiResponse();
            foreach (var invoice in request.InvoiceInfo)
            {
                if (invoice.InvoiceNumber.IsNullOrEmpty())
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = nameof(invoice.InvoiceNumber) + " is missing"
                    });

                    continue;
                }
                if (invoice.OrderId <= 0)
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = nameof(invoice.OrderId) + " is missing"
                    });

                    continue;
                }
                if (!await order.OrderExists(invoice.OrderId))
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = "Order with id " + invoice.OrderId + " not found"
                    });

                    continue;
                }
                
                try
                {
                    await order.UpdateInvoiceNumbersByOrderId(invoice.OrderId, invoice.InvoiceNumber);
                    
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = true,
                    });
                }
                catch
                {
                    status.Status.Add(new NetSuiteExternalApiRecordStatus
                    {
                        Success = false,
                        Message = "Failed to update invoice number for order with id " + invoice.OrderId
                    });
                }
            }
            if (status.Status.Any(x => !x.Success))
            {
                return BadRequest(status);
            }

            return Ok(status);
        }
    }
}