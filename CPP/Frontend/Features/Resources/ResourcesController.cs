using System.Net.Http;
using System.Threading.Tasks;

using CPP.Frontend.Models;
using CPP.Frontend.Options;
using CPP.Frontend.Services.Cache;
using CPP.Frontend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Frontend.Controllers
{
    [Route("resources")]
    public class ResourcesController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;
        private readonly ICacheService _cache;

        public ResourcesController(IOptions<ApiOptions> options, IHttpClientFactory httpClient, ICacheService cache)
        {
            _options = options.Value;
            _httpClient = httpClient;
            _cache = cache;
        }

        [HttpGet]
        [Route("intranet")]
        public async Task<IActionResult> IntranetPosters([FromQuery] string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                var client = _httpClient.CreateClient();
                var response = await client.GetStringAsync(_options.Url + "check-key/" + key);

                var keyResponse = JsonConvert.DeserializeObject<KeyCheckResponse>(response);

                if (keyResponse.IsValid)
                {
                    var posters = await _cache.LoadAsync<CompletePostersOptions>(CacheKeys.CompletePosters);

                    return View("IntranetPosters", posters);
                }
            }

            return View("NotFound");
        }


        [HttpGet]
        [Authorize]
        [Route("federal-contractors")]
        public async Task<IActionResult> Federal()
        {
            var posters = await _cache.LoadAsync<FederalContractorsOptions>(CacheKeys.FederalContractors);

            return View("Federal", posters);
        }


        [HttpGet]
        [Authorize]
        [Route("fill-in-posters")]
        public async Task<IActionResult> FillIns()
        {
            var posters = await _cache.LoadAsync<FillInPostersOptions>(CacheKeys.FillInPosters);

            return View("FillIns", posters);
        }

        [HttpGet]
        [Authorize]
        [Route("compliance-notices")]
        public async Task<IActionResult> ComplianceNotices()
        {
            var posters = await _cache.LoadAsync<CompliancePostersOptions>(CacheKeys.ComplianceNotices);

            return View("ComplianceNotices", posters);
        }

        [HttpGet]
        [Authorize]
        [Route("compliance-postings")]
        public async Task<IActionResult> CompliancePostings()
        {
            var posters = await _cache.LoadAsync<RecommendedPostersOptions>(CacheKeys.RecommendedPostings);

            return View("CompliancePostings", posters);
        }

        [HttpGet]
        [Authorize]
        [Route("california-wage-orders")]
        public IActionResult California()
        {
            return View("California");
        }
    }
}
