using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data.Business.Customers;
using CPP.Data.Business.Generic;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly Data.IDataService _db;

        public LookupsController(Data.IDataService db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("customers")]
        public async Task<ActionResult<List<LookupItem>>> Customers()
        {
            return await _db.Lookups.Customers();
        }

        [HttpGet]
        [Route("customers/cpp")]
        public async Task<ActionResult<List<LookupItem>>> CustomersCpp()
        {
            return await _db.Lookups.Customers(SystemOrigin.CPP);
        }

        [HttpGet]
        [Route("customers/multi")]
        public async Task<ActionResult<List<LookupItem>>> CustomersMulti()
        {
            return await _db.Lookups.Customers(SystemOrigin.Multi);
        }

        [HttpGet]
        [Route("roles")]
        public async Task<ActionResult<List<LookupItem>>> Roles()
        {
            return await _db.Lookups.Roles();
        }

        [HttpGet]
        [Route("sales-reps")]
        public async Task<ActionResult<List<LookupItem>>> SalesReps()
        {
            return await _db.Lookups.SalesReps();
        }

        [HttpGet]
        [Route("items")]
        public async Task<ActionResult<List<LookupItem>>> Items()
        {
            return await _db.Lookups.Items();
        }
        
        [HttpGet]
        [Route("item/prices")]
        public async Task<ActionResult<List<LookupItem>>> ItemPrices()
        {
            return await _db.Lookups.ItemPrices();
        }

        [HttpGet]
        [Route("multi-order/items")]
        public async Task<ActionResult<List<LookupItem>>> MultiOrderItems()
        {
            return await _db.Lookups.MultiOrderItems();
        }
        
        [HttpGet]
        [Route("multi-order/item/prices")]
        public async Task<ActionResult<List<LookupItem>>> MultiOrderItemPrices()
        {
            return await _db.Lookups.MultiOrderItemPrices();
        }

        [HttpGet]
        [Route("itemGroups")]
        public async Task<ActionResult<List<LookupItem>>> ItemGroups()
        {
            return await _db.Lookups.ItemGroups();
        }

        [HttpGet]
        [Route("billingTerms")]
        public async Task<ActionResult<List<LookupItem>>> BillingTerms()
        {
            return await _db.Lookups.BillingTerms();
        }

        [HttpGet]
        [Route("installmentFrequency")]
        public ActionResult<List<LookupItem>> InstallmentFrequency()
        {
            return _db.Lookups.InstallmentFrequency();
        }

        [HttpGet]
        [Route("shipments")]
        public async Task<ActionResult<List<LookupItem>>> Shipments()
        {
            return await _db.Lookups.Shipments();
        }

        [HttpGet]
        [Route("shippingProviders")]
        public ActionResult<List<LookupItem>> ShippingProviders()
        {
            return _db.Lookups.ShippingProviders();
        }

        [HttpGet]
        [Route("shippingMethods")]
        public ActionResult<List<LookupItem>> ShippingMethods()
        {
            return _db.Lookups.ShippingMethods();
        }

        [HttpGet]
        [Route("siteStatuses")]
        public ActionResult<List<LookupItem>> SiteStatuses()
        {
            return _db.Lookups.SiteStatuses();
        }

        [HttpGet]
        [Route("planYears")]
        public ActionResult<List<LookupItem>> PlanYears()
        {
            return _db.Lookups.PlanYears();
        }

        [HttpGet]
        [Route("states")]
        public ActionResult<List<LookupItem>> States()
        {
            return _db.Lookups.States();
        }

        [HttpGet]
        [Route("provinces")]
        public ActionResult<List<LookupItem>> Provinces()
        {
            return _db.Lookups.Provinces();
        }

        [HttpGet]
        [Route("frenchProvinces")]
        public ActionResult<List<LookupItem>> FrenchProvinces()
        {
            return _db.Lookups.FrenchProvinces();
        }

        [HttpGet]
        [Route("statesAndProvinces")]
        public ActionResult<List<LookupItem>> StatesAndProvinces()
        {
            List<LookupItem> result = _db.Lookups.States();
            result.AddRange(_db.Lookups.Provinces());

            return result;
        }

        [HttpGet]
        [Route("dashboards")]
        public async Task<ActionResult<List<LookupItem>>> Dashboards()
        {
            return await _db.Lookups.Dashboards();
        }

        [HttpGet]
        [Route("menus")]
        public async Task<ActionResult<List<LookupItem>>> Menus()
        {
            return await _db.Lookups.Menus();
        }

        [HttpGet]
        [Route("invoiceFrequency")]
        public ActionResult<List<LookupItem>> InvoiceFrequency()
        {
            return _db.Lookups.InvoiceFrequency();
        }

        [HttpGet]
        [Route("telecommuteRenewalYears")]
        public ActionResult<List<LookupItem>> TelecommuteRenewalYears()
        {
            return _db.Lookups.TelecommuteRenewalYears();
        }
    }
}
