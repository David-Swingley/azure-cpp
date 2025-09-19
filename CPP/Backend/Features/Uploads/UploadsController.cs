using CPP.Backend.Utilities;

using Microsoft.AspNetCore.Mvc;

namespace CPP.Backend.Features.Uploads
{
    [Route("uploads")]
    [Authorize]
    public class UploadsController : Controller
    {
        [Route("locations")]
        public IActionResult Locations()
        {
            var location = new Data.Business.Locations.Location();

            return View("Locations", location);
        }

        [Route("auto-items")]
        public IActionResult AutoItems()
        {
            return View("AutoItems");
        }

        [Route("returns")]
        public IActionResult Returns()
        {
            return View("Returns");
        }

        [Route("address-compare")]
        public IActionResult AddressCompare()
        {
            var location = new Data.Business.Locations.Location();

            return View("AddressCompare", location);
        }

        [Route("employee-pdfs")]
        public IActionResult EmployeePDFs()
        {
            var ui = new Data.Business.CustomerEmployeePDFs.UploadItem();

            return View("EmployeePDFs", ui);
        }

        [HttpPost]
        [Route("employee-pdfs")]
        public IActionResult EmployeePDFs([FromForm] long customerId)
        {
            var ui = new Data.Business.CustomerEmployeePDFs.UploadItem
            {
                CustomerId = customerId
            };

            return View("EmployeePDFs", ui);
        }

        [Route("multi-customer")]
        public IActionResult MultiCustomers()
        {
            return View("MultiCustomers");
        }

        [Route("pricing")]
        public IActionResult Pricing()
        {
            return View("Pricing");
        }

        [Route("quickbooks")]
        public IActionResult QuickBooks()
        {
            return View("QuickBooks");
        }

        [Route("quickbooks-notes")]
        public IActionResult QuickBooksNotes()
        {
            return View("QuickBooksNotes");
        }

        [Route("customers")]
        public IActionResult Customers()
        {
            return View("Customers");
        }

        [Route("address-groups/emails")]
        public IActionResult AddressGroupEmails()
        {
            return View("AddressGroupEmails");
        }

        [Route("locations/emails")]
        public IActionResult LocationEmails()
        {
            return View("LocationEmails");
        }
    }
}
