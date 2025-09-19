using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;
using CPP.Data.Business.AddressGroups;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.AddressGroups
{
    [Route("address-groups")]
    [Authorize]
    public class AddressGroupsController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public AddressGroupsController(
            IOptions<ApiOptions> options,
            IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        [Route("create")]
        public IActionResult Create()
        {
            AddressGroup addressGroup = new();

            return View("CreateEdit", addressGroup);
        }

        [HttpPost("create")]
        public IActionResult Create([FromForm] long customerId)
        {
            AddressGroup addressGroup = new()
            {
                CustomerId = customerId,
            };

            return View("CreateEdit", addressGroup);
        }

        [Route("{id:long}")]
        public async Task<IActionResult> Detail(long id)
        {
            AddressGroup addressGroup = await GetAddressGroup(id);
            if (addressGroup == null)
            {
                return NotFound();
            }

            return View("Detail", addressGroup);
        }

        [Route("{id:long}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            AddressGroup addressGroup = await GetAddressGroup(id);
            if (addressGroup == null)
            {
                return NotFound();
            }

            return View("CreateEdit", addressGroup);
        }

        private async Task<AddressGroup> GetAddressGroup(long id)
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync(_options.Url + "address-groups/" + id);

            var addressGroup = JsonConvert.DeserializeObject<AddressGroup>(response);

            return addressGroup;
        }
    }
}
