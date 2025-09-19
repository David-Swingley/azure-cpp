using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Items;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("multi-order/auto-items")]
    [Produces("application/json")]
    [ApiController]
    public class MultiOrderAutoItemsController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public MultiOrderAutoItemsController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<MultiOrderAutoItem>>> List() {
            return await _db.MultiOrderAutoItems.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MultiOrderAutoItem>> Get(int id) {
            return await _db.MultiOrderAutoItems.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<MultiOrderAutoItem>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.MultiOrderAutoItems.SearchAsync(request);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<MultiOrderAutoItem>> Add(MultiOrderAutoItem autoItem) {
            await _db.MultiOrderAutoItems.Add(autoItem);

            return CreatedAtAction(nameof(Get), new { id = autoItem.AutoItemId }, autoItem);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.MultiOrderAutoItems.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.MultiOrderAutoItems.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
