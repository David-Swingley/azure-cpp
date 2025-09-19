using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.Security.Users
{
    [Route("security/roles")]
    public class RolesController : Controller {

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public RolesController(IOptions<ApiOptions> options, IHttpClientFactory httpClient) {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("")]
        [Authorize]
        public async Task<IActionResult> Index() {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "roles");

            return View("Index", response);
        }

        [Route("create")]
        [Authorize]
        public IActionResult Create() {
            var role = new CPP.Data.Business.Roles.Role();

            return View("CreateEdit", role);
        }


        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Detail(int id) {
            if (id == 1) {
                return NotFound();
            }

            var role = await GetRole(id);

            if (role == null) {
                return NotFound();
            }

            return View("Detail", role);
        }


        [Route("{id:int}/edit")]
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            if (id == 1) {
                return NotFound();
            }

            var role = await GetRole(id);

            if (role == null) {
                return NotFound();
            }

            return View("CreateEdit", role);
        }

        private async Task<CPP.Data.Business.Roles.Role> GetRole(int id) {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "roles/" + id);

            var roles = JsonConvert.DeserializeObject<CPP.Data.Business.Roles.Role>(response);
            return roles;
        }
    }
}
