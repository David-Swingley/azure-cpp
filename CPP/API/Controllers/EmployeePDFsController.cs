using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CPP.Data.Business.CustomerEmployeePDFs;
using Microsoft.AspNetCore.JsonPatch;
using CPP.Data;

namespace CPP.API.Controllers {
    [Route("employee-pdfs")]
    [Produces("application/json")]
    [ApiController]
    public class EmployeePDFsController : ControllerBase {

        private readonly Data.IDataService _db = null;
        private readonly IEmailService _emailService;

        public EmployeePDFsController(Data.IDataService db, IEmailService emailService) {
            _db = db;
            _emailService = emailService;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerEmployeePDF>> Get(int id) {
            return await _db.EmployeePDFs.GetByIdAsync(id);
        }


        [HttpPost]
        [Route("")]
        public async Task<ActionResult<CustomerEmployeePDF>> Add(CustomerEmployeePDF item) {
            var employee = await _db.EmployeePDFs.Add(item);

            if(employee == null) {
                return BadRequest("Email address is already in use");
            }
            return CreatedAtAction(nameof(Get), new { id = item.EmployeePDFId }, item);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch) {
            if (patch == null) {
                return BadRequest();
            }

            var employee = await _db.EmployeePDFs.Update(id, patch);

            if (employee == false) {
                return BadRequest("Email address is already in use");
            }


            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            if (!await _db.EmployeePDFs.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
}
