using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Items;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("item-groups")]
    [Produces("application/json")]
    [ApiController]
    public class ItemGroupsController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public ItemGroupsController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<ItemGroup>>> List() {
            return await _db.ItemGroups.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemGroup>> Get(int id) {
            return await _db.ItemGroups.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<ItemGroup>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.ItemGroups.SearchAsync(request);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<ItemGroup>> Add(ItemGroup itemGroup) {
            await _db.ItemGroups.Add(itemGroup);

            return CreatedAtAction(nameof(Get), new { id = itemGroup.ItemGroupId }, itemGroup);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.ItemGroups.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.ItemGroups.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
