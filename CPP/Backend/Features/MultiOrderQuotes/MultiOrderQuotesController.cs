using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Customers
{
    [Route("multi-order/quotes")]
    public class MultiOrderQuotesController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public MultiOrderQuotesController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public IActionResult Quotes([FromQuery(Name = "q")] string q) {
            Data.Business.Generic.SearchRequest sr = new Data.Business.Generic.SearchRequest() {
                Query = q
            };

            if (string.IsNullOrEmpty(q)) {
                sr = null;
            }

            return View("Quotes", sr);
        }
        

        [Route("upload")]
        [Authorize]
        public IActionResult Upload() {
            var order = new CPP.Data.Business.MultiOrder.NewOrderWithItems();

            return View("Upload", order);
        }

        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var order = await GetOrder(id);

            if (order == null) {
                return NotFound();
            }

            return View("Edit", order);
        }


        private async Task<CPP.Data.Business.MultiOrder.Order> GetOrder(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/orders/" + id);

            var order = JsonConvert.DeserializeObject<CPP.Data.Business.MultiOrder.Order>(response);

            return order;
        }
    }
}
