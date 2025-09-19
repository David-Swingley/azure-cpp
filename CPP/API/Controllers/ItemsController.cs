using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Items;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class ItemsController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public ItemsController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<Item>>> List() {
            return await _db.Items.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> Get(int id) {
            return await _db.Items.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<Item>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.Items.SearchAsync(request);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Item>> Add(Item item) {
            await _db.Items.Add(item);

            return CreatedAtAction(nameof(Get), new { id = item.ItemId }, item);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.Items.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.Items.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
