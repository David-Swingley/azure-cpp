using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Items;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("auto-items")]
    [Produces("application/json")]
    [ApiController]
    public class AutoItemsController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public AutoItemsController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<AutoItem>>> List() {
            return await _db.AutoItems.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AutoItem>> Get(int id) {
            return await _db.AutoItems.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<AutoItem>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.AutoItems.SearchAsync(request);
        }



        [HttpPost]
        [Route("apply")]
        public async Task<ActionResult<bool>> ApplyToExisting(Data.Business.Generic.Item item) {
            return await _db.Locations.ApplyAutoItems(item.Id);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<ItemGroup>> Add(AutoItem autoItem) {
            await _db.AutoItems.Add(autoItem);

            return CreatedAtAction(nameof(Get), new { id = autoItem.AutoItemId }, autoItem);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.AutoItems.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.AutoItems.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
