using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.Sales
{
    [Route("sales")]
    [Authorize]
    public class SalesController : Controller
    {
        [Route("renewal-report")]
        public IActionResult RenewalReport()
        {
            return View("RenewalReport");
        }

        [Route("item-counts")]
        public IActionResult ItemCounts()
        {
            return View("ItemCounts");
        }

        [Route("price-change-report")]
        public IActionResult PriceChangeReport()
        {
            return View("PriceChangeReport");
        }

        [Route("auto-items-spreadsheet")]
        public IActionResult AutoItemsSpreadsheet()
        {
            return View("AutoItemsSpreadsheet");
        }
    }
}
