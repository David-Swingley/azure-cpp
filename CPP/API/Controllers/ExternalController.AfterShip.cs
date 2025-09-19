using System;
using System.Threading.Tasks;

using CPP.API.Filters.AfterShip;
using CPP.API.Queries;
using CPP.Data.Business.Tracking;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using Newtonsoft.Json;

namespace CPP.API.Controllers
{
    public partial class ExternalController
    {
        private const string TestTrackingId = "000000000000000000000000";
        private const string TrackingEventName = "tracking_update";

        [Route("aftership/tracking")]
        [HttpPost]
        [ValidateAfterShipIPs(Order = 0)]
        [ValidateAfterShipHmac(Order = 1)]
        public async Task<IActionResult> UpdateTracking(AfterShipTrackingRequest request)
        {
            _logger.LogDebug(JsonConvert.SerializeObject(request));

            if (request.msg == null)
            {
                return BadRequest(nameof(request.msg));
            }

            if (request.msg.id == TestTrackingId ||
                !string.Equals(request.@event, TrackingEventName, StringComparison.OrdinalIgnoreCase))
            {
                return NoContent();
            }

            TrackingDto tracking = _trackingService.Map(request.msg);

            if (!await _db.ShippedOrders.UpdateByTrackingAsync(tracking))
            {
                return BadRequest();
            }

            return Ok();
        }
    }
}
