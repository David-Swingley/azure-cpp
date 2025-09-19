using CPP.Backend.Utilities;
using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.EmailLogs
{
    [Route("email-logs")]
    [Authorize]
    public class EmailLogsController : Controller
    {
        [Route("")]
        [HttpGet]
        public IActionResult Index()
        {
            return View("Index", new EmailLogSearchRequest());
        }
    }
}
