using System.Net.Http;
using System.Threading.Tasks;

using CPP.Data.Business.CustomerLogins;
using CPP.Frontend.Models;
using CPP.Frontend.Options;
using CPP.Frontend.Services.Cache;
using CPP.Frontend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Frontend.Controllers
{
    [Route("locations")]
    public class LocationsController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;
        private readonly ICacheService _cache;
        
        public LocationsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient, ICacheService cache)
        {
            _options = options.Value;
            _cache = cache;
            _httpClient = httpClient;
        }

        [HttpGet]
        [Authorize]
        [Route("")]
        public IActionResult ViewLocations()
        {
            return View("ViewLocations");
        }

        [HttpGet]
        [Authorize]
        [Route("verify")]
        public IActionResult Verify()
        {
            return View("Verify");
        }

        [HttpGet]
        [Authorize]
        [Route("renewals")]
        public IActionResult Renewals()
        {
            return View("Renewals");
        }

        [HttpGet]
        [Authorize]
        [Route("replacements")]
        public IActionResult Replacements()
        {
            return View("Replacements");
        }

        [HttpGet]
        [Authorize]
        [Route("shipment-history")]
        public IActionResult ShipmentHistory()
        {
            return View("ShipmentHistory");
        }

        [HttpGet]
        [Route("create")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public IActionResult Create()
        {
            return View("Create");
        }

        [HttpGet]
        [Route("edit/{id:long}")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public IActionResult Edit(long id)
        {
            return View("Edit", id);
        }

        [HttpGet]
        [Route("replace/{id:long}")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public IActionResult Replace(long id)
        {
            return View("Replace", id);
        }

        [HttpGet]
        [Authorize]
        [Route("is-my-poster-current")]
        public async Task<IActionResult> AllPosters()
        {
            var posters = await _cache.LoadAsync<CompletePostersOptions>(CacheKeys.CompletePosters);

            return View("AllPosters", posters);
        }

        [HttpGet]
        [Route("intranet")]
        public async Task<IActionResult> IntranetLocations([FromQuery] string key)
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "check-key/" + key);

            var keyResponse = JsonConvert.DeserializeObject<KeyCheckResponse>(response);

            if (keyResponse.IsValid)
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

                return View("IntranetLocations", keyResponse);
            }

            return View("NotFound");
        }

        [HttpGet]
        [Route("intranet-replace/{id:long}")]
        public async Task<IActionResult> IntranetReplace(long id, [FromQuery] string key)
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "check-key/" + key);

            var keyResponse = JsonConvert.DeserializeObject<KeyCheckResponse>(response);

            if (keyResponse.IsValid)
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

                IntranetReplacementRequest irr = new()
                {
                    CustomerId = keyResponse.CustomerId,
                    LocationId = id
                };

                return View("IntranetReplace", irr);
            }

            return View("NotFound");
        }
    }
}
