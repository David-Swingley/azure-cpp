using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Generic;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Customers
{
    [Route("customers")]
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public CustomersController(IOptions<ApiOptions> options, IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("")]
        public IActionResult Index(string q)
        {
            SearchRequest sr = new()
            {
                Query = q,
            };
            if (string.IsNullOrEmpty(q))
            {
                sr = null;
            }

            return View("Index", sr);
        }

        [Route("create")]
        public IActionResult Create()
        {
            Customer customer = new();

            return View("CreateEdit", customer);
        }

        [Route("{id:int}")]
        public async Task<IActionResult> Detail(int id)
        {
            Customer customer = await GetCustomer(id, true);
            if (customer == null)
            {
                return NotFound();
            }

            return View("Detail", customer);
        }

        [Route("{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            Customer customer = await GetCustomer(id);
            if (customer == null)
            {
                return NotFound();
            }

            return View("CreateEdit", customer);
        }

        [Route("{id:int}/pricing")]
        public async Task<IActionResult> Pricing(int id)
        {
            Customer customer = await GetCustomer(id, true, false);
            if (customer == null)
            {
                return NotFound();
            }

            return View("Pricing", customer);
        }

        [Route("{id:int}/company-pdf")]
        public async Task<IActionResult> CompanyPDF(int id)
        {
            Customer customer = await GetCustomer(id, false, false);
            if (customer == null)
            {
                return NotFound();
            }

            return View("CompanyPDF", customer);
        }

        [Route("{id:int}/employee-pdf")]
        public async Task<IActionResult> EmployeePDF(int id)
        {
            Customer customer = await GetCustomer(id, false, true);
            if (customer == null)
            {
                return NotFound();
            }

            return View("EmployeePDF", customer);
        }

        [Route("{id:int}/employee-pdf-email")]
        public async Task<IActionResult> EmployeePDFEmail(int id)
        {
            Customer customer = await GetCustomer(id, false, false);
            if (customer == null)
            {
                return NotFound();
            }

            return View("EmployeePDFEmail", customer);
        }

        [Route("edit-origin")]
        public IActionResult EditOrigin()
        {
            return View("EditOrigin", new Item());
        }

        private async Task<Customer> GetCustomer(
            int id,
            bool includePricing = false,
            bool includeEmployeePDF = false)
        {
            var client = _httpClient.CreateClient();

            var pricingString = includePricing ? "/with-pricing" : "";
            var employeePDFString = includeEmployeePDF ? "/with-employee-pdf" : "";

            var response = await client.GetStringAsync(_options.Url + "customers/" + id + pricingString + employeePDFString);

            var customer = JsonConvert.DeserializeObject<Customer>(response);

            return customer;
        }
    }
}
