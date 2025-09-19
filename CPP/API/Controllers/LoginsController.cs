using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.CustomerLogins;
using Microsoft.AspNetCore.JsonPatch;
using CPP.Data;

namespace CPP.API.Controllers {
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class LoginsController : ControllerBase {

        private readonly Data.IDataService _db = null;
        private readonly IEmailService _emailService;

        public LoginsController(Data.IDataService db, IEmailService emailService) {
            _db = db;
            _emailService = emailService;
        }


        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<CustomerLogin>>> List() {
            return await _db.Logins.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerLogin>> Get(int id) {
            return await _db.Logins.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<CustomerLogin>>> Search(Data.Business.Generic.SearchRequest request) {
            return await _db.Logins.SearchAsync(request);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<CustomerLogin>> Add(CustomerLogin item) {
            var login = await _db.Logins.Add(item, _emailService);

            if(login == null) {
                return BadRequest("Email address is already in use");
            }
            return CreatedAtAction(nameof(Get), new { id = item.LoginId }, item);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            var login = await _db.Logins.Update(id, patch);
            if (login == false) {
                return BadRequest("Email address is already in use");
            }


            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.Logins.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
