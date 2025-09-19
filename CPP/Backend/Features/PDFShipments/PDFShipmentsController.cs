using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.PDFShipments
{
    [Route("pdf-shipments")]
    public class PDFShipmentsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public PDFShipmentsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "pdf-shipments");

            return View("Index", response);
        }


        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var shipment = new CPP.Data.Business.PDFShipments.PDFShipment();

            return View("CreateEdit", shipment);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var shipment = await GetPDFShipment(id);

            if (shipment == null) {
                return NotFound();
            }

            return View("Detail", shipment);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var shipment = await GetPDFShipment(id);

            if (shipment == null) {
                return NotFound();
            }

            return View("CreateEdit", shipment);
        }


        [Route("{id:int}/email")]
        [Authorize]
        public async Task<IActionResult> PDFEmail(int id) {
            var shipment = await GetPDFShipmentWithEmail(id);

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


        private async Task<CPP.Data.Business.PDFShipments.PDFShipment> GetPDFShipment(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "pdf-shipments/" + id);

            var shipment = JsonConvert.DeserializeObject<CPP.Data.Business.PDFShipments.PDFShipment>(response);

            return shipment;
        }

        private async Task<CPP.Data.Business.PDFShipments.PDFShipment> GetPDFShipmentWithEmail(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "pdf-shipments/" + id + "/email");

            var shipment = JsonConvert.DeserializeObject<CPP.Data.Business.PDFShipments.PDFShipment>(response);

            return shipment;
        }
    }
}
