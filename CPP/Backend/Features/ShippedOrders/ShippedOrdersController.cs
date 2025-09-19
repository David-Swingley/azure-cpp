using System;

using CPP.Backend.Utilities;
using CPP.Data.Business.ShippedOrders;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.ShippedOrders
{
    [Route("shipped-orders")]
    [Authorize]
    public class ShippedOrdersController : Controller
    {
        [Route("")]
        public IActionResult Index()
        {
            return View("Index", new ShippedOrderSearchItem());
        }

        [HttpPost]
        [Route("")]
        public IActionResult Index([FromQuery(Name = "q")] string q, [FromForm] long customerId)
        {
            var sos = new ShippedOrderSearchItem();

            sos.CustomerId = customerId;
            sos.StartDate = DateTime.Now.AddYears(-2);

            return View("Index", sos);
        }

        [Route("import-tracking")]
        public IActionResult ImportTracking()
        {
            return View("ImportTracking", new ShippedOrderSearchItem());
        }
    }
}
