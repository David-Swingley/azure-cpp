using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data.Business.FulfillmentOrders;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Reshipments;
using CPP.Data.Business.UpdateOrders;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly Data.IDataService _db;

        public LocationsController(Data.IDataService db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Location>> Get(long id)
        {
            return await _db.Locations.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<Location>>> Search(LocationSearchRequest request)
        {
            return await _db.Locations.SearchAsync(request);
        }

        [HttpPost]
        [Route("search-bulk-edit")]
        public async Task<ActionResult<List<Location>>> SearchBulkEdit(LocationSearchRequest request)
        {
            return await _db.Locations.SearchBulkEditAsync(request);
        }

        [HttpPost]
        [Route("renew")]
        public async Task<ActionResult<bool>> Renew(LocationRenewalRequest request)
        {
            return await _db.Locations.RenewLocationsAsync(request);
        }

        [HttpPost]
        [Route("set-shipping")]
        public async Task<ActionResult<bool>> SetShipping(LocationSetShippingRequest request)
        {
            return await _db.Locations.SetShippingAsync(request);
        }

        [HttpPost]
        [Route("set-ship-date")]
        public async Task<ActionResult<bool>> SetShipDate(LocationSetShipDateRequest request)
        {
            return await _db.Locations.SetShipDateAsync(request);
        }

        [HttpPost]
        [Route("inactivate")]
        public async Task<ActionResult<bool>> Inactivate(List<Item> items)
        {
            return await _db.Locations.InactivateLocationsAsync(items);
        }

        [HttpPost]
        [Route("on-hold")]
        public async Task<ActionResult<bool>> OnHold(List<Item> items)
        {
            return await _db.Locations.SetOnHoldLocationsAsync(items);
        }

        [HttpPost]
        [Route("donotrenew")]
        public async Task<ActionResult<bool>> DoNotRenew(List<Item> items)
        {
            return await _db.Locations.DoNotRenewLocationsAsync(items);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Location>> Add(Location location)
        {
            await _db.Locations.Add(location);

            return CreatedAtAction(nameof(Get), new { id = location.LocationId }, location);
        }

        [HttpPost]
        [Route("quick-replace")]
        public async Task<ActionResult<bool>> QuickReplace(List<Item> items)
        {
            return await _db.Locations.QuickReplaceLocationsAsync(items);
        }

        [HttpPost]
        [Route("create-replacement")]
        public async Task<ActionResult<bool>> CreateReplacement(LocationReplacementRequest request)
        {
            return await _db.Locations.OrderReplacementsFromAdmin(request.LocationId, request.Items, request.NoBill);
        }

        [HttpPost]
        [Route("create-update")]
        public async Task<ActionResult<bool>> CreateUpdateOrder(UpdateOrderRequest request)
        {
            return await _db.Locations.CreateUpdateOrderFromAdmin(request.LocationId, request.Items, request.NoBill);
        }

        [HttpPost]
        [Route("create-reshipment")]
        public async Task<ActionResult<bool>> CreateReshipment(ReshipmentRequest request)
        {
            return await _db.Locations.CreateReshipmentFromAdmin(request);
        }

        [HttpPost]
        [Route("bulk-create-reshipment")]
        public async Task<ActionResult<bool>> BulkCreateReshipment(BulkReshipmentRequest request)
        {
            return await _db.Locations.BulkCreateReshipmentFromAdmin(request);
        }

        [HttpPost]
        [Route("create-ecompliance-order")]
        public async Task<ActionResult<bool>> CreateEComplianceUpdate(EComplianceOrderRequest request)
        {
            return await _db.Locations.CreateEComplianceOrderFromAdmin(request.CustomerId, request.Renewal);
        }

        [HttpPost]
        [Route("{id}/create-renewal")]
        public async Task<ActionResult<bool>> CreateRenewal(long id)
        {
            return await _db.Locations.CreateFulfillmentOrderFromAdmin(id);
        }

        [HttpPost]
        [Route("{id}/initial-addresses")]
        public async Task<IActionResult> AddInitialAddress(long id, LocationInitialAddress address)
        {
            address.LocationId = id;

            if (!await _db.Locations.TryAddInitialAddress(address))
            {
                return BadRequest();
            }

            return StatusCode(StatusCodes.Status201Created, address);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch)
        {
            if (patch == null)
            {
                return BadRequest();
            }

            await _db.Locations.Update(id, patch);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _db.Locations.Delete(id))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
