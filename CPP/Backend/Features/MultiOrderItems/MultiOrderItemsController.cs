using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Items
{
    [Route("multi-order/items")]
    public class MultiOrderItemsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public MultiOrderItemsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/items");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var item = new CPP.Data.Business.Items.Item();

            return View("CreateEdit", item);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var item = await GetItem(id);

            if (item == null) {
                return NotFound();
            }

            return View("Detail", item);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var item = await GetItem(id);

            if (item == null) {
                return NotFound();
            }

            return View("CreateEdit", item);
        }

        private async Task<CPP.Data.Business.Items.Item> GetItem(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/items/" + id);

            var item = JsonConvert.DeserializeObject<CPP.Data.Business.Items.Item>(response);

            return item;
        }
    }
}
