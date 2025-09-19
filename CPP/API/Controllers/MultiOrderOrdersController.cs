using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.MultiOrder;
using CPP.Data.Business.Reshipments;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CPP.API.Controllers
{
    [Route("multi-order/orders")]
    [Produces("application/json")]
    [ApiController]
    public class MultiOrderOrdersController : ControllerBase
    {
        private readonly Data.IDataService _db;

        public MultiOrderOrdersController(Data.IDataService db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(long id) {
            return await _db.MultiOrders.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<OrderSearchResponse>>> Search(OrderSearchRequest request) {
            return await _db.MultiOrders.SearchAsync(request);
        }

        [HttpPost]
        [Route("upload")]
        public async Task<ActionResult<NewOrderWithItems>> Upload(NewOrderWithItemsNoValidation order) {
            var alreadyExists = await _db.MultiOrders.CheckQuoteNumber(order.QuoteNumber);
            if (alreadyExists) {
                return StatusCode(412);
            }
            
            // convert to null if empty string, for proper validation
            order.BillToEmailCC1 = string.IsNullOrWhiteSpace(order.BillToEmailCC1) ? null : order.BillToEmailCC1;
            order.BillToEmailCC2 = string.IsNullOrWhiteSpace(order.BillToEmailCC2) ? null : order.BillToEmailCC2;
            order.BillToEmailCC3 = string.IsNullOrWhiteSpace(order.BillToEmailCC3) ? null : order.BillToEmailCC3;
            order.BillToEmailCC4 = string.IsNullOrWhiteSpace(order.BillToEmailCC4) ? null : order.BillToEmailCC4;
            order.BillToEmailCC5 = string.IsNullOrWhiteSpace(order.BillToEmailCC5) ? null : order.BillToEmailCC5;

            order.Locations.ForEach(l =>
            {
                if (string.IsNullOrWhiteSpace(l.Data.ShipMethod))
                {
                    l.Data.ShipMethod = order.DefaultShippingMethod;
                }
            });
            
            // separate validation to have better control over the response
            var validationOrder = order as NewOrderWithItems;
            ValidationContext vc = new ValidationContext(validationOrder, serviceProvider: HttpContext.RequestServices, items: null);
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(validationOrder, vc, validationResults, true);
            
            if (!isValid) {
                return BadRequest();
            }

            var o = await _db.MultiOrders.AddWithItems(order);

            if (o == null) {
                return BadRequest();
            }

            return CreatedAtAction(nameof(Get), new { id = order.OrderId }, order);
        }

        [HttpGet("shipped/{id}")]
        public async Task<ActionResult<ShippedOrderWithItems>> GetShipped(long id)
        {
            return await _db.MultiOrders.GetShippedByIdAsync(id);
        }

        [HttpPost]
        [Route("shipped")]
        public async Task<ActionResult<List<ShippedOrder>>> Search(ShippedOrderSearchRequest request)
        {
            return await _db.MultiOrders.SearchShippedAsync(request);
        }

        [HttpPost("{id}/sendtoprocessing")]
        public async Task<IActionResult> SendToProcessing(long id) {
            if (!await _db.MultiOrders.SendToProcessing(id)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("{id}/createorder")]
        public async Task<IActionResult> CreateOrder(long id) {
            if (!await _db.MultiOrders.CreateOrder(id)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("{id}/addlocation")]
        public async Task<IActionResult> AddLocation(long id, NewLocation location) {
            if (!await _db.MultiOrders.AddLocation(id, location)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("{id}/revert")]
        public async Task<IActionResult> Revert(long id) {
            if (!await _db.MultiOrders.Revert(id)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(long id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            //look for invoiceNumber update
            var inv = patch.Operations.Where(x => x.path == "/invoiceNumber").FirstOrDefault();
            if(inv != null) {
                var alreadyExists = await _db.MultiOrders.CheckInvoiceNumber(id, inv.value.ToString());
                if (alreadyExists) {
                    return StatusCode(412);
                }
            }

            await _db.MultiOrders.Update(id, patch);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id) {
            if (!await _db.MultiOrders.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("locations")]
        public async Task<IActionResult> UpdateLocation(List<Data.Business.Generic.PatchList> items) {
            await _db.MultiOrders.UpdateLocations(items);

            return NoContent();
        }


        [HttpPost("locations")]
        public async Task<IActionResult> DeleteLocations(List<long> locationIds) {
            if (!await _db.MultiOrders.DeleteLocations(locationIds)) {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost]
        [Route("create-reshipment")]
        public async Task<ActionResult<bool>> CreateReshipment(ReshipmentRequest request)
        {
            return await _db.MultiOrders.CreateReshipmentFromAdmin(request);
        }

        [HttpPost]
        [Route("bulk-create-reshipment")]
        public async Task<ActionResult<bool>> BulkCreateReshipment(BulkReshipmentRequest request)
        {
            return await _db.MultiOrders.BulkCreateReshipmentFromAdmin(request);
        }
    }

    [ValidateNever]
    public class NewOrderWithItemsNoValidation : NewOrderWithItems
    {
        
    }
}
