using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Logins
{
    [Route("logins")]
    public class LoginsController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public LoginsController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }


        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "logins");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var login = new CPP.Data.Business.CustomerLogins.CustomerLogin();

            return View("CreateEdit", login);
        }



        [HttpPost]
        [Route("create")]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] long customerId) {

            var login = new CPP.Data.Business.CustomerLogins.CustomerLogin();
            login.CustomerId = customerId;

            return View("CreateEdit", login);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            var login = await GetLogin(id);

            if (login == null) {
                return NotFound();
            }

            return View("Detail", login);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var login = await GetLogin(id);

            if (login == null) {
                return NotFound();
            }

            return View("CreateEdit", login);
        }

        private async Task<CPP.Data.Business.CustomerLogins.CustomerLogin> GetLogin(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "logins/" + id);

            var login = JsonConvert.DeserializeObject<CPP.Data.Business.CustomerLogins.CustomerLogin>(response);

            return login;
        }
    }
}
