using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Items;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("multi-order/items")]
    [Produces("application/json")]
    [ApiController]
    public class MultiOrderItemsController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public MultiOrderItemsController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<Item>>> List() {
            return await _db.MultiOrderItems.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> Get(int id) {
            return await _db.MultiOrderItems.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<Item>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.MultiOrderItems.SearchAsync(request);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Item>> Add(Item item) {
            await _db.MultiOrderItems.Add(item);

            return CreatedAtAction(nameof(Get), new { id = item.ItemId }, item);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.MultiOrderItems.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.MultiOrderItems.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
