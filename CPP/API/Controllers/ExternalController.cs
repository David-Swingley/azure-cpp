using CPP.Data;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CPP.API.Controllers
{
    [Route("external")]
    [Produces("application/json")]
    [ApiController]
    public partial class ExternalController : ControllerBase
    {
        private readonly ILogger<ExternalController> _logger;
        private readonly IDataService _db;
        private readonly ITrackingService _trackingService;
        private readonly IShipmentConfirmationService _shipmentConfirmationService;
        private readonly ShipmentConfirmationOptions _shipmentConfirmationOptions;

        public ExternalController(
            ILogger<ExternalController> logger,
            IDataService db,
            ITrackingService trackingService,
            IShipmentConfirmationService shipmentConfirmationService,
            IOptions<ShipmentConfirmationOptions> shipmentConfirmationOptions)
        {
            _logger = logger;
            _db = db;
            _trackingService = trackingService;
            _shipmentConfirmationService = shipmentConfirmationService;
            _shipmentConfirmationOptions = shipmentConfirmationOptions.Value;
        }
    }
}
