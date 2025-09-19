using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;
using CPP.Data.Business.Generic;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.MultiOrderOrders
{
    [Route("multi-order")]
    public class MultiOrderOrdersController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public MultiOrderOrdersController(IOptions<ApiOptions> options, IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("orders")]
        [Authorize]
        public IActionResult Orders(string q)
        {
            SearchRequest sr = null;

            if (!string.IsNullOrWhiteSpace(q))
            {
                sr = new SearchRequest
                {
                    Query = q,
                };
            }

            return View("Orders", sr);
        }

        [Route("reshipments")]
        [Authorize]
        public IActionResult Reshipments(string q)
        {
            SearchRequest sr = null;

            if (!string.IsNullOrWhiteSpace(q))
            {
                sr = new SearchRequest
                {
                    Query = q,
                };
            }

            return View("Reshipments", sr);
        }

        [Route("shipped")]
        [Authorize]
        public IActionResult Search()
        {
            return View("Shipped");
        }

        [Route("orders/{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await GetOrder(id);
            if (order == null)
            {
                return NotFound();
            }

            return View("../MultiOrderQuotes/Edit", order);
        }

        private async Task<CPP.Data.Business.MultiOrder.Order> GetOrder(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "multi-order/orders/" + id);

            var order = JsonConvert.DeserializeObject<CPP.Data.Business.MultiOrder.Order>(response);

            return order;
        }
    }
}
