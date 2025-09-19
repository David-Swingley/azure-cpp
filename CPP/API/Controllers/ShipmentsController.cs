using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.ShipmentQueues;
using CPP.Data.Business.Security;
using CPP.Data.Business.Shipments;
using CPP.Data;

namespace CPP.API.Controllers {
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class ShipmentsController : ControllerBase {

        private readonly Data.IDataService _db = null;
        private readonly IEmailService _emailService;

        public ShipmentsController(Data.IDataService db, IEmailService emailService) {
            _db = db;
            _emailService = emailService;
        }

        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<Shipment>>> List() {
            return await _db.Shipments.ListAsync();
        }


        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<Shipment>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.Shipments.SearchAsync(request);
        }

        [HttpGet]
        [Route("queue")]
        public async Task<ActionResult<List<ShipmentQueueItem>>> Queue([FromQuery] string exclude = "") {
            return await _db.ShipmentQueues.ListAsync(exclude);
        }

        [HttpGet]
        [Route("returns")]
        public async Task<ActionResult<List<Data.Business.Returns.Return>>> Returns() {
            return await _db.Returns.ListAsync();
        }

        [HttpPost]
        [Route("queue/delete")]
        public async Task<ActionResult<bool>> DeleteFromQueue(List<Data.Business.Generic.Item> items) {
            return await _db.ShipmentQueues.DeleteFromQueue(items);
        }

        [HttpPost]
        [Route("queue/create")]
        public async Task<ActionResult<bool>> CreateFromQueue(List<ShipmentQueueItem> items) {
            return await _db.ShipmentQueues.CreateFromQueue(items);
        }


        [HttpPost]
        [Route("move-to-queue")]
        public async Task<ActionResult<bool>> MoveToQueue(Data.Business.Generic.Item item) {
            return await _db.ShipmentQueues.MoveToQueue(Convert.ToInt32(item.Id));
        }


        [HttpPost]
        [Route("print-counts")]
        public async Task<ActionResult<List<PrintCountItem>>> PrintCounts(PrintCountRequest request) {
            return await _db.Shipments.GetPrintCountsAsync(request);
        }

        [HttpPost]
        [Route("email-lists")]
        public async Task<ActionResult<List<EmailListItem>>> EmailLists(PrintCountRequest request) {
            return await _db.Shipments.GetEmailCountsAsync(request);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Shipment>> Get(int id) {
            return await _db.Shipments.GetByIdAsync(id);
        }


        [HttpGet("{id}/email")]
        public async Task<ActionResult<Shipment>> GetWithEmail(int id) {
            return await _db.Shipments.GetWithEmailByIdAsync(id);
        }

        [HttpPost]
        [Route("send-email")]
        public async Task<ActionResult<bool>> SendEmail(Data.Business.Generic.Item item) {
            return await _db.Shipments.SendEmail(item.Id);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Shipment>> Add(Shipment shipment) {
            await _db.Shipments.Add(shipment);

            return CreatedAtAction(nameof(Get), new { id = shipment.ShipmentId }, shipment);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.Shipments.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.Shipments.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }

    }
}
