using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.API.Filters;
using CPP.Data;
using CPP.Data.Business.ContactUs;
using CPP.Data.Business.CustomerEmployeePDFs;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.Security;
using CPP.Data.Business.ShippedOrders;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class FEController : ControllerBase
    {
        private readonly IDataService _db;
        private readonly IEmailService _emailService;
        private readonly IShipmentConfirmationService _shipmentConfirmationService;

        public FEController(
            IDataService db,
            IEmailService emailService,
            IShipmentConfirmationService shipmentConfirmationService)
        {
            _db = db;
            _emailService = emailService;
            _shipmentConfirmationService = shipmentConfirmationService;
        }

        /// NON-SECURE METHODS

        [HttpPost]
        [Route("contact-us")]
        public async Task<ActionResult<ContactUsResponse>> ContactUs(ContactUsRequest request) {


            EmailMessage em = new() {
                Type = EmailType.ContactRequest,
            };

            em.Subject = "Contact Request from Website";

            em.Message = "<div>The following contact request was received from the website:<br><br>";

            em.Message += "Name: " + request.Name + "<br>";
            em.Message += "Email: " + request.Email + "<br>";
            em.Message += "Phone " + request.Phone + "<br>";
            em.Message += "Message " + request.Message + "<br>";
            em.Message += "</div>";

            await _emailService.SendEmailAsync(em);



            return NoContent();
        }


        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<CustomerLoginResponse>> CustomerLogin(CustomerLoginRequest request) {
            return await _db.Security.TryCustomerLogin(request);
        }


        [HttpPost]
        [Route("reset-password")]
        public async Task<ActionResult> CustomerPasswordReset(CustomerPasswordResetRequest request) {
            await _db.Security.TryCustomerPasswordReset(request, _emailService);

            return NoContent();
        }


        [HttpGet("check-key/{key}")]
        public async Task<ActionResult<KeyCheckResponse>> CheckKey(string key) {
            return await _db.Customers.CheckKey(key);
        }


        [HttpPost("customer/{id}/locations/search")]
        public async Task<ActionResult<List<Location>>> SearchLocations(long id, CPP.Data.Business.Generic.SearchRequest request) {
            return await _db.Customers.SearchActiveLocationsAsync(id, request.Query);
        }

        [HttpGet("customer/{id}/location/{locId}")]
        public async Task<ActionResult<Location>> GetLocationById(long id, long locId) {
            return await _db.Locations.GetByIdAsync(locId);
        }


        [HttpPost("intranet/customer/{id}/locations/{locId}/replace")]
        public async Task<ActionResult> OrderReplacements(long id, long locId, LocationReplacementRequest replacement) {
            return await ReplaceLocation(id, locId, replacement);
        }


        [HttpPost("customer/{id}/locations/{locId}/replace-approval")]
        public async Task<ActionResult> RequestReplacementApproval(long id, long locId) {

            await _db.Locations.ReplaceApprovalFromCustomer(id, locId, _emailService);

            return NoContent();
        }

        [HttpGet("customer/{id}/shipment-history/details/{locId}")]
        public async Task<ActionResult<List<Data.Business.ShippedOrders.ShippedOrder>>> GetShipmentHistoryDetails(long id, long locId) {
            return await _db.Customers.GetShippedOrderDetailsByIdAsync(id, locId);
        }








        /// SECURE METHODS
        /// 

        [HttpGet("customer/{id}/account/{userId}")]
        [Authorize]
        public async Task<ActionResult<CustomerAccount>> GetUserAccount(long id, long userId) {
            return await _db.Customers.GetCustomerAccount(id,userId);
        }


        [HttpGet("customer/{id}/accounts")]
        [Authorize(CustomerLoginTypes.Admin)]
        public async Task<ActionResult<List<CustomerLogin>>> GetAllUsers(long id) {
            return await _db.Customers.GetLoginsByIdAsync(id, false);
        }


        [HttpPost("customer/{id}/account/add")]
        [Authorize(CustomerLoginTypes.Admin)]
        public async Task<ActionResult> AddLoginFromCustomer(long id, CustomerLogin login) {

            if (login == null) {
                return BadRequest();
            }

            var newLogin = await _db.Customers.AddLoginFromCustomer(id, login);
            if (newLogin == null) {
                return BadRequest("Email address is already in use");
            }

            return NoContent();
        }

        [HttpPatch("customer/{id}/account/{userId}/edit")]
        [Authorize]
        public async Task<ActionResult> EditAccount(long id, long userId, JsonPatchDocument patch) {

            if (patch == null) {
                return BadRequest();
            }

            var login = await _db.Customers.EditLoginFromCustomer(id, userId, patch);
            if (login == false) {
                return BadRequest("Email address is already in use");
            }

            return NoContent();
        }

        [HttpDelete("customer/{id}/account/{userId}/delete")]
        [Authorize(CustomerLoginTypes.Admin)]
        public async Task<ActionResult> DeleteAccount(long id, long userId) {
            await _db.Customers.DeleteLogin(id, userId);

            return NoContent();
        }

        [HttpGet("customer/{id}/employee-emails")]
        [Authorize]
        public async Task<ActionResult<List<CustomerEmployeePDF>>> GetAllEmployeeEmails(long id) {
            return await _db.Customers.GetEmployeePDFsByIdAsync(id);
        }

        [HttpGet("customer/{id}/employee-emails/{emailId}")]
        [Authorize]
        public async Task<ActionResult<CustomerEmployeePDF>> GetEmployeeEmail(long id, long emailId) {
            return await _db.Customers.GetEmployeePDFByEmailIdAsync(id, emailId);
        }

        [HttpPatch("customer/{id}/employee-emails/{emailId}/edit")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> EditEmployeeEmail(long id, long emailId, JsonPatchDocument patch) {

            if (patch == null) {
                return BadRequest();
            }

            var login = await _db.Customers.EditEmployeePDFFromCustomerAsync(id, emailId, patch);
            if (login == false) {
                return BadRequest("Email address is already in use");
            }

            return NoContent();
        }

        [HttpDelete("customer/{id}/employee-emails/{emailId}/delete")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> DeleteEmployeeEmail(long id, long emailId) {
            await _db.Customers.DeleteEmployeePDFAsync(id, emailId);

            return NoContent();
        }


        [HttpGet("customer/{id}/locations")]
        [Authorize]
        public async Task<ActionResult<List<Location>>> GetLocations(long id) {
            return await _db.Customers.GetActiveLocationsByIdAsync(id);
        }

        [HttpGet("customer/{id}/locations/replacements")]
        [Authorize]
        public async Task<ActionResult<List<LocationWithReplacements>>> GetLocationsWithReplacements(long id) {
            return await _db.Customers.GetActiveLocationsWithReplacementsByIdAsync(id);
        }


        [HttpGet("customer/{id}/locations/inactive")]
        [Authorize]
        public async Task<ActionResult<List<Location>>> GetInactiveLocations(long id) {
            return await _db.Customers.GetInactiveLocationsByIdAsync(id);
        }

        [HttpGet("customer/{id}/shipment-queue")]
        [Authorize]
        public async Task<ActionResult<List<Location>>> GetShipmentQueue(long id) {
            return await _db.Customers.GetShipmentQueueByIdAsync(id);
        }


        [HttpGet("customer/{id}/dashboard")]
        [Authorize]
        public async Task<ActionResult<CPP.Data.Business.Dashboards.DashboardResult>> GetDashboard(long id) {
            return await _db.Customers.GetDashboardByIdAsync(id);
        }


        [HttpGet("customer/{id}/upcoming-renewals")]
        [Authorize]
        public async Task<ActionResult<List<Location>>> GetUpcomingRenewals(long id) {
            return await _db.Customers.GetUpcomingRenewalsByIdAsync(id);
        }

        [HttpGet("customer/{id}/shipment-history/by-location")]
        [Authorize]
        public async Task<ActionResult<List<Data.Business.ShippedOrders.ShippedOrder>>> GetShipmentHistory(long id) {
            return await _db.Customers.GetShippedOrdersByIdAsync(id);
        }




        [HttpGet("customer/{id}/shipment-history/by-shipment")]
        [Authorize]
        public async Task<ActionResult<List<Data.Business.ShippedOrders.ShippedOrder>>> GetShipmentHistoryByType(long id) {
            return await _db.Customers.GetShippedOrdersByIdAsync(id);
        }




        [HttpPost("customer/{id}/locations/create")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> CreateLocation(long id, LocationFromCustomer location) {

            if (location == null) {
                return BadRequest();
            }

            await _db.Locations.AddFromCustomer(User.Identity, id, location, _emailService);

            return NoContent();
        }

        [HttpPatch("customer/{id}/locations/{locId}/edit")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> EditLocation(long id, long locId, JsonPatchDocument patch) {

            if (patch == null) {
                return BadRequest();
            }

            await _db.Locations.EditFromCustomer(id, locId, patch);

            return NoContent();
        }


        [HttpPost("customer/{id}/locations/{locId}/inactivate")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> DisableLocation( long id, long locId) {
            await _db.Locations.DisableFromCustomer(User.Identity, id, locId, _emailService);

            return NoContent();
        }

        [HttpPost("customer/{id}/locations/{locId}/replace")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> ReplaceLocation(long id, long locId, LocationReplacementRequest replacement) {
            if (replacement == null)
            {
                return BadRequest();
            }

            await _db.Locations.ReplaceFromCustomer(User.Identity, id, locId, replacement, _emailService);

            return NoContent();
        }

        [HttpPost("customer/{id}/verify-locations")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> VerifyShipmentQueueFromCustomerNew(long id, List<Data.Business.Generic.Item> ids) {

            if (ids == null || ids.Count == 0) {
                return BadRequest();
            }

            await _db.ShipmentQueues.VerifyFromCustomer(id, ids);

            return NoContent();
        }


        [HttpPost("customer/{id}/renew-locations")]
        [Authorize(CustomerLoginTypes.Admin, CustomerLoginTypes.User)]
        public async Task<ActionResult> RenewLocationsFromCustomer(long id, List<Data.Business.Generic.Item> ids) {

            if (ids == null || ids.Count == 0) {
                return BadRequest();
            }

            await _db.Locations.RenewRequestFromCustomer(User.Identity, id, ids, _emailService);

            return NoContent();
        }

        [HttpPost("customer/{id}/orders/{orderId}/confirm-shipment")]
        [Authorize(CustomerLoginTypes.Admin)]
        public async Task<IActionResult> ConfirmShipment(long id, long orderId)
        {
            if (!await _shipmentConfirmationService.ConfirmShipment(orderId))
            {
                return BadRequest();
            }

            return Ok();
        }
    }
}
