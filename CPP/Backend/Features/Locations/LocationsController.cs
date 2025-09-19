using System;
using System.Net.Http;
using System.Threading.Tasks;
using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Locations
{
    [Route("locations")]
    public class LocationsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public LocationsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public IActionResult Index([FromQuery(Name = "q")] string q) {
            Data.Business.Generic.SearchRequest sr = new Data.Business.Generic.SearchRequest() {
                Query = q
            };

            if (string.IsNullOrEmpty(q)) {
                sr = null;
            }

            return View("Index", sr);
        }
        
        [HttpGet]
        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var location = new CPP.Data.Business.Locations.Location();
            location.Status = 1;
            location.StartDate = DateTime.Now;
            location.EndDate = DateTime.Now.AddYears(1);
            location.PlanYear = 1;

            return View("CreateEdit", location);
        }


        [HttpPost]
        [Route("create")]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] long customerId) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "customers/" + customerId + "/with-expiration");

            var customer = JsonConvert.DeserializeObject<CPP.Data.Business.Customers.Customer>(response);
            var location = new CPP.Data.Business.Locations.Location();

            location.CustomerId = customerId;
            location.Status = 1;
            location.StartDate = DateTime.Now;
            if(customer.MostUsedEndDate != null) {
                location.EndDate = customer.MostUsedEndDate;
            }
            else {
                location.EndDate = DateTime.Now.AddYears(1);
            }
            location.PlanYear = customer.DefaultPlanYear;
            location.AddressGroups = customer.AddressGroups;

            return View("CreateEdit", location);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var location = await GetLocation(id);

            if (location == null) {
                return NotFound();
            }

            return View("Detail", location);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [FromQuery]bool nobill = false) {
            var location = await GetLocation(id);

            if (location == null) {
                return NotFound();
            }

            if (nobill) {
                location.NoBill = true;
            }

            return View("CreateEdit", location);
        }

        private async Task<CPP.Data.Business.Locations.Location> GetLocation(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "locations/" + id);

            var location = JsonConvert.DeserializeObject<CPP.Data.Business.Locations.Location>(response);

            return location;
        }



        [Route("upload")]
        [Authorize]
        public IActionResult Upload() {
            var location = new CPP.Data.Business.Locations.Location();

            return View("Upload", location);
        }


        [Route("bulk-edit")]
        [Authorize]
        public IActionResult BulkEdit() {
            var pc = new CPP.Data.Business.Locations.BulkEditItem();
            return View("BulkEdit", pc);
        }

        [Route("renewals")]
        [Authorize]
        public IActionResult Renewals() {
            var pc = new CPP.Data.Business.Locations.BulkEditItem();
            return View("Renewals", pc);
        }
    }
}
