using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Security;
using CPP.Data.Business.PDFShipments;
using CPP.Data;

namespace CPP.API.Controllers {
    [Route("pdf-shipments")]
    [Produces("application/json")]
    [ApiController]
    public class PDFShipmentsController : ControllerBase {

        private readonly Data.IDataService _db = null;
        private readonly IEmailService _emailService;

        public PDFShipmentsController(Data.IDataService db, IEmailService emailService) {
            _db = db;
            _emailService = emailService;
        }

        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<PDFShipment>>> List() {
            return await _db.PDFShipments.ListAsync();
        }


        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<PDFShipment>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.PDFShipments.SearchAsync(request);
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<PDFShipment>> Get(int id) {
            return await _db.PDFShipments.GetByIdAsync(id);
        }


        [HttpGet("{id}/email")]
        public async Task<ActionResult<PDFShipment>> GetWithEmail(int id) {
            return await _db.PDFShipments.GetWithEmailByIdAsync(id);
        }

        [HttpPost]
        [Route("send-email")]
        public async Task<ActionResult<bool>> SendEmail(Data.Business.Generic.Item item) {
            return await _db.PDFShipments.SendEmail(Convert.ToInt32(item.Id), _emailService);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<PDFShipment>> Add(PDFShipment shipment) {
            await _db.PDFShipments.Add(shipment);

            return CreatedAtAction(nameof(Get), new { id = shipment.PDFShipmentId }, shipment);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.PDFShipments.Update(id, patch);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.PDFShipments.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }

    }
}
