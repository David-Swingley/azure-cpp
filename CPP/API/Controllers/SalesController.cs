using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.Sales;

using Microsoft.AspNetCore.Mvc;

namespace CPP.API.Controllers
{
    [Route("[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly IDataService _db;

        public SalesController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("renewal-report")]
        public async Task<ActionResult<List<RenewalReportItem>>> RenewalReport(RenewalReportRequest request)
        {
            return await _db.Pricing.GetRenewalReportAsync(request);
        }

        [HttpPost]
        [Route("price-change-report")]
        public async Task<ActionResult<List<PriceChangeReportItem>>> PriceChangeReport(PriceChangeReportRequest request)
        {
            return await _db.Pricing.GetPriceChangeReportAsync(request);
        }
    }
}
