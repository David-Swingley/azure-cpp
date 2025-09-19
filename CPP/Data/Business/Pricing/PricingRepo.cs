using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Locations;
using CPP.Data.Business.Sales;
using CPP.Data.Business.Uploads;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Pricing
{
    public class PricingRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public PricingRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<RenewalReportItem>> GetRenewalReportAsync(RenewalReportRequest request)
        {
            await using var db = new DB.CPPContext(_options);

            var results = new List<RenewalReportItem>();

            var query = db.Locations
                .Include(x => x.Customer)
                .ThenInclude(x => x.Pricings)
                .Include(x => x.Customer)
                .ThenInclude(x => x.CustomerLogins)
                .Where(x => x.LocationType == LocationType.Physical.ToInt() &&
                            x.Status == 2 &&
                            x.EndDate >= request.ExpirationStartDate &&
                            x.EndDate <= request.ExpirationEndDate)
                .AsQueryable();

            if (request.CustomerId > 0)
            {
                query = query.Where(x => x.CustomerId == request.CustomerId);
            }

            if (!string.IsNullOrWhiteSpace(request.SalesRep))
            {
                query = query.Where(x => x.Customer.SalesRep == request.SalesRep);
            }

            var locations = await query
                .AsNoTracking()
                .OrderBy(x => x.CustomerId).ThenBy(x => x.EndDate)
                .ToListAsync();

            DB.Entities.Location lastLocation = null;
            RenewalReportItem item = new();

            foreach (var loc in locations)
            {
                var pricing = loc.Customer.Pricings.FirstOrDefault();

                if (lastLocation == null || lastLocation.CustomerId != loc.CustomerId ||
                    lastLocation.EndDate != loc.EndDate)
                {
                    item = new();
                    item.CustomerId = loc.CustomerId;
                    item.CustomerName = loc.Customer.Name;
                    item.CustomerLogins = loc.Customer.CustomerLogins.ToList();
                    item.SalesRep = loc.Customer.SalesRep;
                    item.ExpirationDate = (System.DateTime)loc.EndDate;
                    item.NumberOfLocations = 1;
                    item.Prorated = loc.Customer.IsProRated;

                    if (pricing != null)
                    {
                        item.Fed1yr = pricing.Fed1yr;
                        item.Cpp501yr = pricing.Cpp501yr;
                        item.Cpp601yr = pricing.Cpp601yr;
                        item.Cpp801yr = pricing.Cpp801yr;

                        item.Fed2yr = pricing.Fed2yr;
                        item.Cpp502yr = pricing.Cpp502yr;
                        item.Cpp602yr = pricing.Cpp602yr;
                        item.Cpp802yr = pricing.Cpp802yr;

                        item.Fed3yr = pricing.Fed3yr;
                        item.Cpp503yr = pricing.Cpp503yr;
                        item.Cpp603yr = pricing.Cpp603yr;
                        item.Cpp803yr = pricing.Cpp803yr;
                    }

                    results.Add(item);
                }
                else
                {
                    item.NumberOfLocations += 1;
                }

                lastLocation = loc;
            }

            return results;
        }

        public async Task<PricingUploadResult> ProcessFromUpload(List<PricingUploadValidated> records)
        {
            using var db = new DB.CPPContext(_options);

            PricingUploadResult result = new();

            List<DB.Entities.Pricing> updates = new();

            foreach (PricingUploadValidated record in records)
            {
                DB.Entities.Customer customer =
                    await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerId == record.CustomerId);
                if (customer == null)
                {
                    continue;
                }

                DB.Entities.Pricing pricing =
                    await db.Pricings.AsNoTracking().FirstOrDefaultAsync(p => p.CustomerId == customer.CustomerId);
                if (pricing == null)
                {
                    pricing = new DB.Entities.Pricing
                    {
                        Customer = customer
                    };

                    ++result.RecordsAdded;
                }
                else
                {
                    ++result.RecordsUpdated;
                }

                pricing.Fed1yr = record.Fed1yr;
                pricing.Cpp501yr = record.Cpp501yr;
                pricing.Cpp601yr = record.Cpp601yr;
                pricing.Cpp801yr = record.Cpp801yr;
                pricing.Fed2yr = record.Fed2yr;
                pricing.Cpp502yr = record.Cpp502yr;
                pricing.Cpp602yr = record.Cpp602yr;
                pricing.Cpp802yr = record.Cpp802yr;
                pricing.Fed3yr = record.Fed3yr;
                pricing.Cpp503yr = record.Cpp503yr;
                pricing.Cpp603yr = record.Cpp603yr;
                pricing.Cpp803yr = record.Cpp803yr;
                pricing.NewOrderShippingCost = record.NewOrderShippingCost;
                pricing.ReplacementShippingCost = record.ReplacementShippingCost;
                pricing.Preorder = record.Preorder;
                pricing.PreOrderShippingCost = record.PreOrderShippingCost;
                pricing.CanadianShippingCost = record.CanadianShippingCost;
                pricing.Replacement50 = record.Replacement50;

                updates.Add(pricing);
            }

            db.UpdateRange(updates);
            await db.SaveChangesAsync();

            return result;
        }

        public async Task<List<PriceChangeReportItem>> GetPriceChangeReportAsync(PriceChangeReportRequest request)
        {
            using var db = new DB.CPPContext(_options);

            var query = db.PricingHistories
                .Include(x => x.Customer)
                .OrderBy(x => x.DateChanged)
                .AsQueryable()
                .AsNoTracking();

            if (request.CustomerId > 0)
            {
                query = query.Where(x => x.CustomerId == request.CustomerId);
            }

            if (!string.IsNullOrWhiteSpace(request.SalesRep))
            {
                query = query.Where(x => x.Customer.SalesRep == request.SalesRep);
            }

            if (request.StartDate != null)
            {
                query = query.Where(x => x.DateChanged >= request.StartDate);
            }

            if (request.EndDate != null)
            {
                query = query.Where(x => x.DateChanged <= request.EndDate);
            }

            var result = await query.ToListAsync();
            
            return result.Select(x =>
                {
                    var priceChange = string.Empty;
                    if (x.NewPrice == 0)
                    {
                        priceChange = "N/A";
                    }
                    else if(x.OldPrice == 0)
                    {
                        priceChange = "N/A"; 
                    }
                    else
                    {
                        priceChange = ((x.NewPrice - x.OldPrice) / x.OldPrice * 100).ToString("0.00") + "%";
                    }
                    
                    return new PriceChangeReportItem
                    {
                        CustomerId = x.CustomerId,
                        CustomerName = x.Name,
                        SalesRep = x.Customer.SalesRep,
                        DateChanged = x.DateChanged,
                        OldPrice = x.OldPrice,
                        NewPrice = x.NewPrice,
                        PriceChange = priceChange 
                    };
                }).ToList();
        }
    }
}