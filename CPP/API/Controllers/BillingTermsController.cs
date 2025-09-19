using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data.Business.BillingTerms;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("billing-terms")]
    [Produces("application/json")]
    [ApiController]
    public class BillingTermsController : ControllerBase
    {
        private readonly Data.IDataService _db;

        public BillingTermsController(Data.IDataService db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<BillingTerm>>> List()
        {
            return await _db.BillingTerms.ListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BillingTerm>> Get(int id)
        {
            return await _db.BillingTerms.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<BillingTerm>>> Search(Data.Business.Generic.SearchRequest request)
        {
            return await _db.BillingTerms.SearchAsync(request);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<BillingTerm>> Add(BillingTerm billingTerm)
        {
            await _db.BillingTerms.Add(billingTerm);

            return CreatedAtAction(
                nameof(Get), new
                {
                    id = billingTerm.BillingTermId
                },
                billingTerm);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, JsonPatchDocument patch)
        {
            if (patch == null)
            {
                return BadRequest();
            }

            await _db.BillingTerms.Update(id, patch);

            return NoContent();
        }
    }
}
