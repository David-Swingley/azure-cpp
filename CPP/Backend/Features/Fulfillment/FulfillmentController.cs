using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;
using CPP.Data.Business.FulfillmentOrders;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Replacements;
using CPP.Data.Business.Reshipments;
using CPP.Data.Business.UpdateOrders;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Fulfillment
{
    [Route("fulfillment")]
    [Authorize]
    public class FulfillmentController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public FulfillmentController(IOptions<ApiOptions> options, IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("orders")]
        public async Task<IActionResult> Orders()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/orders");

            var locations = JsonConvert.DeserializeObject<List<Location>>(response);
            
            locations.ForEach(x =>
            {
                x.ShippingCost = x.ShippingCostFulfillment ?? x.ShippingCost;
                x.ShippingCarrier = x.ShippingCarrierFulfillment ?? x.ShippingCarrier;
            });

            return View("FulfillOrders", locations);
        }

        [Route("replacements")]
        public async Task<IActionResult> Replacements()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/replacements");

            var locations = JsonConvert.DeserializeObject<List<ReplacementOrder>>(response);

            return View("FulfillReplacements", locations);
        }

        [Route("update-orders")]
        public async Task<IActionResult> UpdateOrders()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/update-orders");

            var locations = JsonConvert.DeserializeObject<List<UpdateOrder>>(response);

            return View("FulfillQuantityUpdates", locations);
        }

        [Route("reshipments")]
        public async Task<IActionResult> Reshipments()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/reshipments");

            var locations = JsonConvert.DeserializeObject<List<Reshipment>>(response);

            return View("FulfillReshipments", locations);
        }

        [Route("eCompliance-orders")]
        public async Task<IActionResult> EComplianceOrders()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/eCompliance-orders");

            var orders = JsonConvert.DeserializeObject<List<FulfillmentOrder>>(response);

            return View("FulfillECompliance", orders);
        }
        
        [Route("renewals")]
        public async Task<IActionResult> Renewals()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/renewals");

            var locations = JsonConvert.DeserializeObject<List<FulfillmentOrder>>(response);

            return View("FulfillRenewals", locations);
        }

        [Route("billOnly-orders")]
        public async Task<IActionResult> BillOnlyOrders()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "fulfillment/billOnly-orders");

            var locations = JsonConvert.DeserializeObject<List<FulfillmentOrder>>(response);

            return View("FulfillBillOnly", locations);
        }
    }
}
