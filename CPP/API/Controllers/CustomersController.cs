using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.CustomerEmployeePDFs;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.ShippedOrders;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CPP.API.Controllers
{
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IDataService _db;

        public CustomersController(IDataService db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> Get(long id) {
            return await _db.Customers.GetByIdAsync(id);
        }

        [HttpGet("{id}/with-expiration")]
        public async Task<ActionResult<Customer>> GetWithExpiration(long id) {
            return await _db.Customers.GetByIdWithExpirationAsync(id);
        }

        [HttpGet("{id}/with-pricing")]
        public async Task<ActionResult<Customer>> GetWithPricing(long id) {
            return await _db.Customers.GetByIdWithPricingAsync(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<CustomerSearchResponse>>> Search(CustomerSearchRequest request) {
            return await _db.Customers.SearchAsync(request);
        }


        [HttpGet("{id}/locations")]
        public async Task<ActionResult<List<Location>>> GetLocations(long id) {
            return await _db.Customers.GetLocationsByIdAsync(id);
        }

        [HttpGet("{id}/logins")]
        public async Task<ActionResult<List<CustomerLogin>>> GetLogins(long id) {
            return await _db.Customers.GetLoginsByIdAsync(id, true);
        }

        [HttpGet("{id}/address-groups")]
        public async Task<ActionResult<List<AddressGroup>>> GetAddressGroups(long id)
        {
            return await _db.AddressGroups.ListByCustomerIdAsync(id);
        }

        [HttpGet("{id}/employee-pdfs")]
        public async Task<ActionResult<List<CustomerEmployeePDF>>> GetEmployeePDFs(long id) {
            return await _db.Customers.GetEmployeePDFsByIdAsync(id);
        }

        [HttpGet("{id}/recent-shipments")]
        public async Task<ActionResult<List<ShippedOrder>>> GetRecentShipments(long id) {
            return await _db.Customers.GetRecentShipmentsByIdAsync(id);
        }

        [HttpGet("{id}/location-shipments/{locId}")]
        public async Task<ActionResult<List<ShippedOrder>>> GetRecentShipmentsForLocation(long id, long locId) {
            return await _db.Customers.GetShippedOrderDetailsByIdAsync(id, locId);
        }

        [HttpGet("{id}/location-billOnly-orders/{locId}")]
        public async Task<ActionResult<List<ShippedOrder>>> GetBillOnlyOrdersLocation(long id, long locId)
        {
            return await _db.Customers.GetShippedOrderDetailsByIdAsync(id, locId, ShippedOrderType.BillOnly);
        }

        [HttpPost]
        [Route("")]
        public async Task<ActionResult<Customer>> Add(CustomerNoValidaton customer)
        {
            var validationCustomer = customer as Customer;
            if (!TryValidateModel(validationCustomer)) {
                return BadRequest("Invalid customer data");
            }
            var c = await _db.Customers.Add(customer, _db.Locations);

            if (c == null) {
                return BadRequest("Email address is already in use");
            }

            return CreatedAtAction(nameof(Get), new { id = customer.CustomerId }, customer);
        }


        [HttpPost]
        [Route("{id}/pricing")]
        public async Task<ActionResult<Customer>> UpdatePricing(Pricing pricing) {
            var c = await _db.Customers.UpdatePricing(pricing);

            return NoContent();
        }

        [HttpPost]
        [Route("{id}/reactivate")]
        public async Task<ActionResult<Customer>> ReactivateCustomer(long id) {
            var c = await _db.Customers.Reactivate(id);

            return NoContent();
        }

        [HttpPost]
        [Route("{id}/employee-pdf-email")]
        public async Task<ActionResult<Customer>> UpdateCustomEmail(EmployeePDFEmail email) {
            var c = await _db.Customers.UpdateEmployeePDFEmail(email);

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(long id, JsonPatchDocument patch)
        {
            if (patch == null)
            {
                return BadRequest();
            }

            JsonPatchDocument customerPatch = new();
            JsonPatchDocument eComplianceLocationPatch = new();
            bool updateTelecommuteFields = false;

            foreach (Operation operation in patch.Operations)
            {
                if (!operation.path.StartsWith("/eComplianceLocation"))
                {
                    customerPatch.Operations.Add(operation);

                    if (operation.path.StartsWith("/telecommute") && !updateTelecommuteFields)
                    {
                        updateTelecommuteFields = true;
                    }
                }
                else
                {
                    Operation copy = new(operation.op, operation.path, operation.from, operation.value);
                    copy.path = copy.path.Replace("eComplianceLocation", string.Empty);
                    eComplianceLocationPatch.Operations.Add(copy);
                }
            }

            if (eComplianceLocationPatch.Operations.Count > 0 || updateTelecommuteFields)
            {
                if (!await _db.Locations.UpdateEComplianceByCustomer(id, eComplianceLocationPatch))
                {
                    return BadRequest();
                }
            }

            if (customerPatch.Operations.Count > 0 &&
                !await _db.Customers.Update(id, customerPatch))
            {
                return BadRequest();
            }

            return NoContent();
        }

        [HttpPatch("{id}/system-origin")]
        public async Task<IActionResult> ToggleSystemOrigin(long id)
        {
            if (!await _db.Customers.UpdateSystemOrigin(id))
            {
                return BadRequest();
            }

            return NoContent();
        }

        [HttpPatch]
        [Route("{id}/ecompliance-items")]
        public async Task<IActionResult> SyncEComplianceItems(long id)
        {
            if (!await _db.Locations.SyncEComplianceItems(id))
            {
                return BadRequest();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id) {
            if (!await _db.Customers.Delete(id)) {
                return NotFound();
            }

            return NoContent();
        }
    }
    
    [ValidateNever]
    public class CustomerNoValidaton : Customer
    {
        
    }
}
