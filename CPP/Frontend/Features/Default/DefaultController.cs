using CPP.Frontend.Models;
using CPP.Frontend.Options;
using CPP.Frontend.Services.Sessions;
using CPP.Frontend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CPP.Frontend.Controllers
{
    public class DefaultController : Controller
    {
        private readonly ApiOptions _options;
        private readonly ISessionService _session;

        public DefaultController(
            IOptions<ApiOptions> options,
            ISessionService session)
        {
            _options = options.Value;
            _session = session;
        }

        [Authorize]
        [Route("/")]
        [Route("homepage")]
        public IActionResult Index()
        {
            return View("Dashboard");
        }

        [Authorize]
        [Route("my-account")]
        public IActionResult MyAccount()
        {
            return View("MyAccount");
        }

        [Authorize]
        [Route("users")]
        public IActionResult Users()
        {
            return View("Users");
        }

        [HttpGet]
        [Route("privacy-policy")]
        public IActionResult PrivacyPolicy()
        {
            return View("PrivacyPolicy");
        }

        [Authorize]
        [Route("employee-emails")]
        public IActionResult EmployeeEmails()
        {
            return View("EmployeeEmails");
        }

        [HttpGet]
        [Route("password-reset")]
        public IActionResult PasswordReset()
        {
            var appData = new AppData
            {
                User = null,
                Config = new AppData.ConfigData
                {
                    ApiUrl = _options.Url
                }
            };

            RouteData.Values.Add("data", appData);

            return View("PasswordReset");
        }

        [HttpGet]
        [Route("contact-us")]
        public IActionResult ContactUs()
        {
            var appData = new AppData
            {
                User = null,
                Config = new AppData.ConfigData {
                    ApiUrl = _options.Url
                }
            };

            RouteData.Values.Add("data", appData);

            return View("ContactUs");
        }

        [HttpGet]
        [Route("login")]
        public IActionResult Login(string url = null)
        {
            _session.AppUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/";

            var appData = new AppData
            {
                User = null,
                Config = new AppData.ConfigData
                {
                    ApiUrl = _options.Url,
                    AppUrl = _session.AppUrl
                }
            };

            RouteData.Values.Add("data", appData);

            _session.Remove(HttpContext);

            return View((object)url);
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login([FromForm] AppData.UserData login)
        {
            login.Url ??= Url.Content("~/");

            _session.CreateAsync(HttpContext, login);

            return LocalRedirect(login.Url);
        }

        [HttpGet]
        [Route("logout")]
        public IActionResult Logoff()
        {
            _session.Remove(HttpContext);

            return LocalRedirect("/login");
        }

        [HttpGet]
        [Route("shipment-confirmation")]
        public IActionResult ShipmentConfirmation(bool success)
        {
            var appData = new AppData
            {
                User = null,
                Config = new AppData.ConfigData
                {
                    ApiUrl = _options.Url
                }
            };

            RouteData.Values.Add("data", appData);

            return View(success);
        }
    }
}
