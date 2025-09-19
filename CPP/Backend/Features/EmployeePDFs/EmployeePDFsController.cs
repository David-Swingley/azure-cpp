using System;
using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Logins
{
    [Route("employee-pdf")]
    public class EmployeePDFsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public EmployeePDFsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [HttpPost]
        [Route("create")]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] long customerId) {

            var employee = new CPP.Data.Business.CustomerEmployeePDFs.CustomerEmployeePDF();
            employee.CustomerId = customerId;
            employee.RenewalDate = DateTime.Now.AddYears(1);

            return View("CreateEdit", employee);
        }


        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var employee = await GetLogin(id);

            if (employee == null) {
                return NotFound();
            }

            return View("CreateEdit", employee);
        }

        private async Task<CPP.Data.Business.CustomerEmployeePDFs.CustomerEmployeePDF> GetLogin(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "employee-pdfs/" + id);

            var employee = JsonConvert.DeserializeObject<CPP.Data.Business.CustomerEmployeePDFs.CustomerEmployeePDF>(response);

            return employee;
        }
    }
}
