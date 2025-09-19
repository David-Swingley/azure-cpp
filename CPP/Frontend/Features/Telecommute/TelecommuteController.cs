using System.Threading.Tasks;

using CPP.Frontend.Options;
using CPP.Frontend.Services.Cache;
using CPP.Frontend.Utilities;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Frontend.Controllers
{
    [Route("telecommute")]
    public class TelecommuteController : Controller
    {
        private readonly ICacheService _cache;

        public TelecommuteController(ICacheService cache)
        {
            _cache = cache;
        }

        [HttpGet]
        [Authorize]
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var posters = await _cache.LoadAsync<TelecommutePostersOptions>(CacheKeys.TelecommutePosters);

            return View("TelecommutePosters", posters);
        }


        [HttpGet]
        [Authorize]
        [Route("canada")]
        public async Task<IActionResult> Canada()
        {
            var posters = await _cache.LoadAsync<CanadaTelecommutePostersOptions>(CacheKeys.CanadaTelecommutePosters);

            return View("CanadaTelecommutePosters", posters);
        }
    }
}
