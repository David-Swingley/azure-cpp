using CPP.Data;
using CPP.Data.Business.Uploads;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("ping")]
    [Produces("application/json")]
    [ApiController]
    public class PingController : ControllerBase
    {
        public PingController(IDataService db, IUploadService uploadService)
        {
        }

        [HttpGet("")]
        public ActionResult Ping()
        {
            return Ok();
        }
    }
}
