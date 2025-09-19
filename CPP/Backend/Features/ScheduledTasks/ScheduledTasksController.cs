using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Backend.Utilities;
using CPP.Data.Business.Tasks;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Features.ScheduledTasks
{
    [Route("scheduled-tasks")]
    [Authorize]
    public class ScheduledTasksController : Controller
    {
        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClientFactory;

        public ScheduledTasksController(
            IOptions<ApiOptions> options,
            IHttpClientFactory httpClientFactory)
        {
            _options = options.Value;
            _httpClientFactory = httpClientFactory;
        }

        [Route("")]
        public async Task<IActionResult> Index()
        {
            HttpClient client = _httpClientFactory.CreateClient();
            string response = await client.GetStringAsync(_options.Url + "scheduled-tasks");
            
            return View("Index", response);
        }

        [Route("create")]
        public IActionResult Create()
        {
            ScheduledTask task = new();

            return View("CreateEdit", task);
        }

        [Route("{id}/edit")]
        public async Task<IActionResult> Edit(long id)
        {
            var task = await GetTask(id);
            if (task == null)
            {
                return NotFound();
            }

            return View("CreateEdit", task);
        }

        private async Task<ScheduledTask> GetTask(long id)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            string response = await client.GetStringAsync(_options.Url + "scheduled-tasks/" + id);

            return JsonConvert.DeserializeObject<ScheduledTask>(response);
        }
    }
}
