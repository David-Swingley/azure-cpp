using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.API.Filters;
using CPP.Data;
using CPP.Data.Business.Generic;
using CPP.Data.Business.ShippedOrders;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("shipped-orders")]
    [Produces("application/json")]
    [ApiController]
    public class ShippedOrdersController : ControllerBase
    {
        private readonly IDataService _db;
        private readonly IShipmentConfirmationService _shipmentConfirmationService;

        public ShippedOrdersController(
            IDataService db,
            IShipmentConfirmationService shipmentConfirmationService)
        {
            _db = db;
            _shipmentConfirmationService = shipmentConfirmationService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShippedOrderWithItems>> Get(long id)
        {
            return await _db.ShippedOrders.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<ShippedOrder>>> Search(ShippedOrderRequest request)
        {
            return await _db.ShippedOrders.SearchAsync(request);
        }

        [HttpPost]
        [Route("bulk-edit")]
        public async Task<ActionResult<bool>> BulkEdit(BulkShippedOrderEditRequest request)
        {
            return await _db.ShippedOrders.BulkEditFromAdmin(request);
        }

        [HttpPost]
        [Route("delete")]
        public async Task<ActionResult<bool>> Delete(List<Item> items)
        {
            return await _db.ShippedOrders.Delete(items);
        }

        [HttpPost]
        [Route("{id}/confirm-shipment")]
        [Authorize]
        public async Task<IActionResult> ConfirmShipment(long id)
        {
            if (!await _shipmentConfirmationService.ConfirmShipment(id))
            {
                return BadRequest();
            }

            return Ok();
        }
    }
}
