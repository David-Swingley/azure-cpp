using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Security.Users
{
    [Route("security/users")]
    public class UsersController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public UsersController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "users");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var user = new CPP.Data.Business.Users.User();

            return View("CreateEdit", user);
        }

        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {

            if (id == 1) {
                return NotFound();
            }

            var user = await GetUser(id);

            if (user == null) {
                return NotFound();
            }

            return View("Detail", user);
        }



        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {

            if (id == 1) {
                return NotFound();
            }

            var user = await GetUser(id);

            if (user == null) {
                return NotFound();
            }

            return View("CreateEdit", user);
        }

        private async Task<CPP.Data.Business.Users.User> GetUser(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "users/" + id);

            var user = JsonConvert.DeserializeObject<CPP.Data.Business.Users.User>(response);
            return user;
        }
    }
}
