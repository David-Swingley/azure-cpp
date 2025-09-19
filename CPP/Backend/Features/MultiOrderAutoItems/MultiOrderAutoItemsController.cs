using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Items
{
    [Route("multi-order/auto-items")]
    public class MultiOrderAutoItemsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public MultiOrderAutoItemsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/auto-items");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var item = new Data.Business.Items.AutoItem();

            return View("CreateEdit", item);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var item = await GetAutoItem(id);

            if (item == null) {
                return NotFound();
            }

            return View("Detail", item);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var item = await GetAutoItem(id);

            if (item == null) {
                return NotFound();
            }

            return View("CreateEdit", item);
        }

        private async Task<Data.Business.Items.AutoItem> GetAutoItem(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/auto-items/" + id);

            var item = JsonConvert.DeserializeObject<CPP.Data.Business.Items.AutoItem>(response);

            return item;
        }
    }
}
