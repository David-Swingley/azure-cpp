using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data.Business.FulfillmentOrders;
using CPP.Data.Business.Generic;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Replacements;
using CPP.Data.Business.Reshipments;
using CPP.Data.Business.UpdateOrders;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("fulfillment")]
    [Produces("application/json")]
    [ApiController]
    public class FulfillmentController : ControllerBase
    {
        private readonly Data.IDataService _db;

        public FulfillmentController(Data.IDataService db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("orders")]
        public async Task<ActionResult<List<Location>>> Orders()
        {
            return await _db.Locations.GetNewOrdersAsync();
        }

        [HttpPost]
        [Route("orders/search")]
        public async Task<ActionResult<List<Location>>> SearchOrders(SearchRequest request)
        {
            return await _db.Locations.GetNewOrdersAsync(request);
        }

        [HttpPost]
        [Route("orders/delete")]
        public async Task<ActionResult<bool>> DeleteFromFulfillment (List<Item> items)
        {
            return await _db.Locations.DeleteFromFulfillment(items);
        }

        [HttpPost]
        [Route("orders/create")]
        public async Task<ActionResult<bool>> CreateFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateFromFulfillment(items);
        }

        [HttpPatch]
        [Route("orders/update")]
        public async Task<ActionResult<bool>> UpdateFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateFromFulfillment(items);

            return NoContent();
        }

        [HttpGet]
        [Route("replacements")]
        public async Task<ActionResult<List<ReplacementOrder>>> Replacements()
        {
            return await _db.Locations.SearchReplacementOrdersAsync();
        }

        [HttpPost]
        [Route("replacements/search")]
        public async Task<ActionResult<List<ReplacementOrder>>> SearchReplacements(SearchRequest request)
        {
            return await _db.Locations.SearchReplacementOrdersAsync(request);
        }

        [HttpPost]
        [Route("replacements/delete")]
        public async Task<ActionResult<bool>> DeleteReplacementFromFulfillment(List<Item> items)
        {
            return await _db.Locations.DeleteReplacementFromFulfillment(items);
        }

        [HttpPost]
        [Route("replacements/create")]
        public async Task<ActionResult<bool>> CreateReplacementFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateReplacementFromFulfillment(items);
        }

        [HttpPatch]
        [Route("replacements/update")]
        public async Task<ActionResult<bool>> UpdateReplacementFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateReplacementFromFulfillment(items);

            return NoContent();
        }

        [HttpGet]
        [Route("update-orders")]
        public async Task<ActionResult<List<UpdateOrder>>> UpdateOrders()
        {
            return await _db.Locations.SearchUpdateOrdersAsync();
        }

        [HttpPost]
        [Route("update-orders/search")]
        public async Task<ActionResult<List<UpdateOrder>>> SearchUpdateOrders(SearchRequest request)
        {
            return await _db.Locations.SearchUpdateOrdersAsync(request);
        }

        [HttpPost]
        [Route("update-orders/delete")]
        public async Task<ActionResult<bool>> DeleteUpdateOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.DeleteUpdateOrderFromFulfillment(items);
        }

        [HttpPost]
        [Route("update-orders/create")]
        public async Task<ActionResult<bool>> CreateUpdateOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateUpdateOrderFromFulfillment(items);
        }

        [HttpPatch]
        [Route("update-orders/update")]
        public async Task<ActionResult<bool>> UpdateUpdateOrderFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateUpdateOrderFromFulfillment(items);

            return NoContent();
        }

        [HttpGet]
        [Route("reshipments")]
        public async Task<ActionResult<List<Reshipment>>> Reshipments() 
        {
            return await _db.Locations.SearchReshipmentOrdersAsync();
        }

        [HttpPost]
        [Route("reshipments/search")]
        public async Task<ActionResult<List<Reshipment>>> SearchReshipments(SearchRequest request)
        {
            return await _db.Locations.SearchReshipmentOrdersAsync(request);
        }

        [HttpPost]
        [Route("reshipments/delete")]
        public async Task<ActionResult<bool>> DeleteReshipmentFromFulfillment(List<Item> items)
        {
            return await _db.Locations.DeleteReshipmentFromFulfillment(items);
        }

        [HttpPost]
        [Route("reshipments/create")]
        public async Task<ActionResult<bool>> CreateReshipmentFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateReshipmentFromFulfillment(items);
        }

        [HttpPatch]
        [Route("reshipments/update")]
        public async Task<ActionResult<bool>> UpdateReshipmentFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateReshipmentFromFulfillment(items);

            return NoContent();
        }
        
        [HttpGet]
        [Route("renewals")]
        public async Task<ActionResult<List<FulfillmentOrder>>> Renewals()
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(true);
        }
        
        [HttpPost]
        [Route("renewals/search")]
        public async Task<ActionResult<List<FulfillmentOrder>>> SearchRenewals(SearchRequest request)
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(true, request: request);
        }

        [HttpPost]
        [Route("renewals/create")]
        public async Task<ActionResult<bool>> CreateRenewalsOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateFulfillmentOrderFromFulfillment(items);
        }

        [HttpPatch]
        [Route("renewals/update")]
        public async Task<ActionResult<bool>> UpdateRenewalsOrderFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateFulfillmentOrderFromFulfillment(items);

            return NoContent();
        }

        [HttpPost]
        [Route("renewals/delete")]
        public async Task<ActionResult<bool>> DeleteRenewals(List<Item> items)
        {
            return await _db.Locations.DeleteFulfillmentOrderFromFulfillment(items);
        }

        [HttpGet]
        [Route("eCompliance-orders")]
        public async Task<ActionResult<List<FulfillmentOrder>>> EComplianceOrders()
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(false, FulfillmentOrderType.eCompliance);
        }

        [HttpPost]
        [Route("eCompliance-orders/search")]
        public async Task<ActionResult<List<FulfillmentOrder>>> SearchEComplianceOrders(SearchRequest request)
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(false, FulfillmentOrderType.eCompliance, request);
        }

        [HttpPost]
        [Route("eCompliance-orders/create")]
        public async Task<ActionResult<bool>> CreateEComplianceOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateFulfillmentOrderFromFulfillment(items);
        }

        [HttpPatch]
        [Route("eCompliance-orders/update")]
        public async Task<ActionResult<bool>> UpdateEComplianceOrderFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateFulfillmentOrderFromFulfillment(items);

            return NoContent();
        }

        [HttpPost]
        [Route("eCompliance-orders/delete")]
        public async Task<ActionResult<bool>> DeleteEComplianceOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.DeleteFulfillmentOrderFromFulfillment(items);
        }

        [HttpGet]
        [Route("billOnly-orders")]
        public async Task<ActionResult<List<FulfillmentOrder>>> BillOnlyOrders()
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(false, FulfillmentOrderType.BillOnly);
        }

        [HttpPost]
        [Route("billOnly-orders/search")]
        public async Task<ActionResult<List<FulfillmentOrder>>> SearchBillOnlyOrders(SearchRequest request)
        {
            return await _db.Locations.SearchFulfillmentOrdersAsync(false, FulfillmentOrderType.BillOnly, request);
        }

        [HttpPost]
        [Route("billOnly-orders/create")]
        public async Task<ActionResult<bool>> CreateBillOnlyOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.CreateFulfillmentOrderFromFulfillment(items);
        }

        [HttpPatch]
        [Route("billOnly-orders/update")]
        public async Task<ActionResult<bool>> UpdateBillOnlyOrderFromFulfillment(List<PatchList> items)
        {
            await _db.Locations.UpdateFulfillmentOrderFromFulfillment(items);

            return NoContent();
        }

        [HttpPost]
        [Route("billOnly-orders/delete")]
        public async Task<ActionResult<bool>> DeleteBillOnlyOrderFromFulfillment(List<Item> items)
        {
            return await _db.Locations.DeleteFulfillmentOrderFromFulfillment(items);
        }
    }
}
