using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.BillingTerms
{

    [Route("billing-terms")]
    public class BillingTermsController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public BillingTermsController(
            IOptions<ApiOptions> options,
            IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "billing-terms");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var item = new Data.Business.BillingTerms.BillingTerm();

            return View("CreateEdit", item);
        }

        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var item = await GetBillingTerm(id);

            if (item == null) {
                return NotFound();
            }

            return View("CreateEdit", item);
        }

        private async Task<Data.Business.BillingTerms.BillingTerm> GetBillingTerm(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "billing-terms/" + id);

            var item = JsonConvert.DeserializeObject<CPP.Data.Business.BillingTerms.BillingTerm>(response);

            return item;
        }
    }
}
