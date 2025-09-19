using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.Users;
using CPP.Data.Business.Security;
using Microsoft.AspNetCore.JsonPatch;

namespace CPP.API.Controllers {
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class UsersController : ControllerBase {

        private readonly Data.IDataService _db = null;

        public UsersController(Data.IDataService db) {
            _db = db;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<User>>> List() {
            return await _db.Users.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id) {
            return await _db.Users.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<User>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.Users.SearchAsync(request);
        }


        [HttpPost]
        [Route("web-login")]
        public async Task<ActionResult<WebLoginResponse>> WebLogin(WebLoginRequest request) {
            return await _db.Security.TryWebLogin(request);
        }


        [HttpPost]
        [Route("web-update-password")]
        public async Task<ActionResult<UpdatePasswordResponse>> WebUpdatePassword(WebUpdatePasswordRequest request) {
            return await _db.Security.TryWebPasswordUpdate(request);
        }


        [HttpPost]
        [Route("web-validate-session")]
        public async Task<ActionResult<WebValidateSessionResponse>> WebValidateSession(WebValidateSessionRequest request) {
            return await _db.Security.TryWebValidateSession(request);
        }






        [HttpPost]
        [Route("")]
        public async Task<ActionResult<User>> Add(User user) {
            await _db.Users.Add(user);

            return CreatedAtAction(nameof(Get), new { id = user.UserId }, user);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            await _db.Users.Update(id, patch);
            //update role in db

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.Users.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
