using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Shipments
{
    [Route("shipments")]
    public class ShipmentsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public ShipmentsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "shipments");

            return View("Index", response);
        }




        [Route("queue")]
        [Authorize]
        public IActionResult Queue() {
            return View("Queue");
        }



        [Route("print-counts")]
        [Authorize]
        public IActionResult PrintCounts() {
            CPP.Data.Business.Shipments.PrintCount pc = new Data.Business.Shipments.PrintCount();
            return View("PrintCounts", pc);
        }


        [Route("email-lists")]
        [Authorize]
        public IActionResult EmailLists() {
            CPP.Data.Business.Shipments.PrintCount pc = new Data.Business.Shipments.PrintCount();
            return View("EmailLists", pc);
        }


        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var shipment = new CPP.Data.Business.Shipments.Shipment();

            return View("CreateEdit", shipment);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var shipment = await GetShipment(id);

            if (shipment == null) {
                return NotFound();
            }

            return View("Detail", shipment);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var shipment = await GetShipment(id);

            if (shipment == null) {
                return NotFound();
            }

            return View("CreateEdit", shipment);
        }


        [Route("{id:int}/email")]
        [Authorize]
        public async Task<IActionResult> Email(int id) {
            var shipment = await GetShipmentWithEmail(id);

            if (shipment == null) {
                return NotFound();
            }

            return View("Email", shipment);
        }


        [Route("preview")]
        [HttpPost]
        [Authorize]
        public IActionResult Preview([FromForm] string previewHTML) {
            return View("Preview", previewHTML);
        }


        [Route("returns")]
        [Authorize]
        public IActionResult Returns() {
            return View("Returns");
        }


        private async Task<CPP.Data.Business.Shipments.Shipment> GetShipment(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "shipments/" + id);

            var shipment = JsonConvert.DeserializeObject<CPP.Data.Business.Shipments.Shipment>(response);

            return shipment;
        }

        private async Task<CPP.Data.Business.Shipments.Shipment> GetShipmentWithEmail(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "shipments/" + id + "/email");

            var shipment = JsonConvert.DeserializeObject<CPP.Data.Business.Shipments.Shipment>(response);

            return shipment;
        }
    }
}
