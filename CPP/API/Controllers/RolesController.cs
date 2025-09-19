using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Roles;
using CPP.Data.Business.Security;

namespace CPP.API.Controllers {
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class RolesController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public RolesController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<Role>>> List() {
            return await _db.Roles.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> Get(int id) {
            return await _db.Roles.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<Role>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.Roles.SearchAsync(request);
        }






        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Role>> Add(Role role) {
            await _db.Roles.Add(role);

            return CreatedAtAction(nameof(Get), new { id = role.RoleId }, role);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.Roles.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.Roles.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
