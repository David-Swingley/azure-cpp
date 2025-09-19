using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CPP.Frontend.Utilities;
using Microsoft.AspNetCore.Mvc;
using CPP.Frontend.Services.Cache;
using CPP.Frontend.Models;

namespace CPP.Frontend.Controllers {
    [Route("help")]
    public class HelpController : Controller {

        private readonly ICacheService _cache;

        public HelpController(ICacheService cache) {
            _cache = cache;
        }

        [Authorize]
        [Route("")]
        public IActionResult Index() {
            return View("HelpCenter");
        }

    }
}
