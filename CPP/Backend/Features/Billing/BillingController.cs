using System.Net.Http;

using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.Locations
{
    [Route("billing")]
    public class BillingController : Controller {

        private readonly IHttpClientFactory _httpClient;

        public BillingController(IHttpClientFactory httpClient) {
            _httpClient = httpClient;
        }


        [Route("ca-tax-calc")]
        [Authorize]
        public IActionResult CATax() {
            return View("CATax");
        }
    }
}
