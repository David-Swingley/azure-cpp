using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("email-logs")]
    [ApiController]
    [Produces("application/json")]
    public class EmailLogsController : ControllerBase
    {
        private readonly IDataService _dataService;

        public EmailLogsController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [Route("")]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            return Ok(await _dataService.EmailLogs.ListAsync());
        }

        [Route("search")]
        [HttpPost]
        public async Task<IActionResult> Search(EmailLogSearchRequest request)
        {
            return Ok(await _dataService.EmailLogs.SearchAsync(request));
        }
    }
}
