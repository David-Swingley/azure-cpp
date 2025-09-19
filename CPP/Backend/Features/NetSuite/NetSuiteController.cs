using CPP.Backend.Utilities;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.NetSuite;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.NetSuite
{
    public class NetSuiteController : Controller
    {
        [Route("netsuite/exports")]
        [Authorize]
        public IActionResult Exports()
        {
            return View("Exports", new NetSuiteFileRequest
            {
                System = SourceSystem.CPP,
                ExcludedOrderTypes = new[] { ShippedOrderType.Revision }
            });
        }

        [Route("netsuite/exports/revisions")]
        [Authorize]
        public IActionResult ExportsRevisions()
        {
            return View("ExportsRevisions", new NetSuiteFileRequest
            {
                System = SourceSystem.CPP,
                IncludedOrderTypes = new[] { ShippedOrderType.Revision }
            });
        }

        [Route("multi-order/netsuite/exports")]
        [Authorize]
        public IActionResult MultiOrderExports()
        {
            return View("Exports", new NetSuiteFileRequest
            {
                System = SourceSystem.Multi
            });
        }
    }
}
