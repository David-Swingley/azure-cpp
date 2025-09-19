using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.Tasks;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("scheduled-tasks")]
    [ApiController]
    [Produces("application/json")]
    public class ScheduledTasksController : ControllerBase
    {
        private readonly IDataService _dataService;

        public ScheduledTasksController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [Route("")]
        [HttpGet]
        public async Task<ActionResult<List<ScheduledTask>>> List()
        {
            return await _dataService.Tasks.ListTasksAsync();
        }

        [Route("{id}")]
        [HttpGet]
        public async Task<ActionResult<ScheduledTask>> Get(long id)
        {
            return await _dataService.Tasks.GetByIdAsync(id);
        }

        [Route("")]
        [HttpPost]
        public async Task<ActionResult<ScheduledTask>> Add(ScheduledTask task)
        {
            await _dataService.Tasks.Add(task);

            return CreatedAtAction(nameof(Get), new { id = task.ScheduledTaskId }, task);
        }

        [Route("{id}")]
        [HttpPatch]
        public async Task<IActionResult> Update(long id, JsonPatchDocument patch)
        {
            if (patch == null)
            {
                return BadRequest();
            }

            await _dataService.Tasks.Update(id, patch);

            return NoContent();
        }

        [Route("{id}")]
        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            if (!await _dataService.Tasks.Delete(id))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
