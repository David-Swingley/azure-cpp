using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.AddressGroups;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("address-groups")]
    [Produces("application/json")]
    [ApiController]
    public class AddressGroupsController : ControllerBase
    {
        private readonly IDataService _db;

        public AddressGroupsController(IDataService db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            AddressGroup addressGroup = await _db.AddressGroups.GetByIdAsync(id);
            if (addressGroup == null)
            {
                return NotFound();
            }

            return Ok(addressGroup);
        }

        [HttpPost("")]
        public async Task<IActionResult> Add(AddressGroup addressGroup)
        {
            await _db.AddressGroups.Add(addressGroup);

            return CreatedAtAction(
                nameof(Get), new
                {
                    id = addressGroup.AddressGroupId,
                },
                addressGroup);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(long id, JsonPatchDocument patch)
        {
            if (!await _db.AddressGroups.Update(id, patch))
            {
                return BadRequest();
            }

            return NoContent();
        }
    }
}
