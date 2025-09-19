using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CPP.Frontend.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CPP.Frontend.Controllers {
    public class HomeController : Controller {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger) {
            _logger = logger;
        }
        
        [Authorize]
        [Route("/RenewalConfirmation")]
        public IActionResult RenewalConfirmation() {
            return View("RenewalConfirmation");
        }

        [Authorize]
        [Route("/ApproachingRenewalDates")]
        public IActionResult ApproachingRenewalDates() {
            return View("ApproachingRenewalDates");
        }

        [Authorize]
        [Route("/CompletePosterDownloads")]
        public IActionResult CompletePosterDownloads() {
            return View("CompletePosterDownloads");
        }

        [Authorize]
        [Route("/ReplaceOrder")]
        public IActionResult ReplaceOrder() {
            return View("ReplaceOrder");
        }

        [Authorize]
        [Route("/PrivacyPolicy")]
        public IActionResult PrivacyPolicy() {
            return View("PrivacyPolicy");
        }

        [Authorize]
        [Route("/UpdatePassword")]
        public IActionResult UpdatePassword() {
            return View("UpdatePassword");
        }

        [Authorize]
        [Route("/EditOrder")]
        public IActionResult EditOrder() {
            return View("EditOrder");
        }

        [Authorize]
        [Route("/ForgotPassword")]
        public IActionResult ForgotPassword() {
            return View("ForgotPassword");
        }

        [Authorize]
        [Route("/CaliforniaWageOrders")]
        public IActionResult CaliforniaWageOrders() {
            return View("CaliforniaWageOrders");
        }

        [Authorize]
        [Route("/ComplianceNotices")]
        public IActionResult ComplianceNotices() {
            return View("ComplianceNotices");
        }

        [Authorize]
        [Route("/ProductFillIn")]
        public IActionResult ProductFillIn() {
            return View("ProductFillIn");
        }

        [Authorize]
        [Route("/RecommendedCompliancePostings")]
        public IActionResult RecommendedCompliancePostings() {
            return View("RecommendedCompliancePostings");
        }

        [Authorize]
        [Route("/FederalContractors")]
        public IActionResult FederalContractors() {
            return View("FederalContractors");
        }

        [Authorize]
        [Route("/IsPosterCurrent")]
        public IActionResult IsPosterCurrent() {
            return View("IsPosterCurrent");
        }

        [Authorize]
        [Route("/PurchaseReplacement")]
        public IActionResult PurchaseReplacement() {
            return View("PurchaseReplacement");
        }

        [Authorize]
        [Route("/VerifyAddress")]
        public IActionResult VerifyAddress() {
            return View("VerifyAddress");
        }

        [Authorize]
        [Route("/ShipmentHistory")]
        public IActionResult ShipmentHistory() {
            return View("ShipmentHistory");
        }

        [Authorize]
        [Route("/LocationsList")]
        public IActionResult LocationsList() {
            return View("LocationsList");
        }

        [Authorize]
        [Route("/viewlocations")]
        public IActionResult ViewLocations() {
            return View("ViewLocations");
        }

        [Authorize]
        [Route("/homepage")]
        public IActionResult Homepage() {
            return View("Homepage");
        }

        [Authorize]
        [Route("/support")]
        public IActionResult Support() {
            return View("Support");
        }

        [Authorize]
        [Route("/AddNewLocation")]
        public IActionResult AddNewLocation() {
            return View("AddNewLocation");
        }

        [Authorize]
        [Route("/myaccount")]
        public IActionResult MyAccount() {
            return View("MyAccount");
        }

        [Authorize]
        [Route("/")]
        public IActionResult Index() {
            return View("Login");
        }

    }
}
