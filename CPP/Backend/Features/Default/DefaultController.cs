using System;
using System.Threading.Tasks;

using CPP.Backend.Models;
using CPP.Backend.Options;
using CPP.Backend.Services.Cache;
using CPP.Backend.Services.Sessions;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CPP.Backend.Features.Default
{
    public class DefaultController : Controller
    {
        private readonly ApiOptions _options;
        private readonly ICacheService _cache;
        private readonly ISessionService _session;

        public DefaultController(
            IOptions<ApiOptions> options,
            ICacheService cache,
            ISessionService session)
        {
            _options = options.Value;
            _cache = cache;
            _session = session;
        }


        [Authorize]
        [Route("/")]
        public IActionResult Index() {
            return View("Dashboard");
        }


        [Authorize]
        [Route("/multi-order")]
        public IActionResult MultiOrder() {
            return View("MultiOrderDashboard");
        }

        [HttpGet]
        [Route("update-cache/{model}")]
        public IActionResult UpdateCache(string model) {
            _cache.RefreshAsync(model);

            return Ok("");
        }


        [HttpGet]
        [Route("login")]
        public IActionResult Login(string url = null) {
            _session.BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}/";

            var appData = new AppData {
                User = null,
                Config = new AppData.ConfigData {
                    ApiUrl = _options.Url,
                    BaseUrl = _session.BaseUrl
                }
            };

            this.RouteData.Values.Add("data", appData);

            _session.Remove(HttpContext);

            return View((object)url);
        }


        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(string name, string key, string url = null) {
            url = url ?? Url.Content("~/");

            await _session.CreateAsync(HttpContext, key);

            return LocalRedirect(url);
        }

        [HttpGet]
        [Route("logoff")]
        public IActionResult Logoff() {
            _session.Remove(HttpContext);

            return LocalRedirect("/login");
        }


        [HttpPost]
        [Route("refreshSession")]
        public ActionResult<DateTime?> RefreshSession() {
            var timestamp = _session.Refresh(HttpContext);

            if (timestamp != null)
                return timestamp;
            else
                return NotFound();
        }
    }
}
