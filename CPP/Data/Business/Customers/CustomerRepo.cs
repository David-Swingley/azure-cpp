using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using CPP.Data.Business.Billing;
using CPP.Data.Business.Cache;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CPP.Data.Business.Uploads;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Customers
{
    public class CustomerRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;
        private readonly IEmailService _emailService;
        private readonly LookupsRepo _lookupsRepo;

        public CustomerRepo(
            DbContextOptions<DB.CPPContext> options,
            IEmailService emailService,
            LookupsRepo lookupsRepo)
        {
            _options = options;
            _emailService = emailService;
            _lookupsRepo = lookupsRepo;
        }

        public async Task<List<CustomerSearchResponse>> GetCustomersById(string customerIds)
        {
            await using var db = new DB.CPPContext(_options);

            var ids = customerIds.Split(',').Select(long.Parse).ToList();

            return await db.Customers
                .Include(c => c.CustomerLogins)
                .Include(c => c.Locations)
                .Where(c => ids.Any(id => id == c.CustomerId))
                .Select(c => CustomerMapper.MapSearchResponse(c))
                .ToListAsync();
        }

        public async Task<List<CustomerSearchResponse>> SearchAsync(CustomerSearchRequest request)
        {
            List<CustomerSearchResponse> results = new();

            await using var db = new DB.CPPContext(_options);

            var query = db.Customers
                .Include(c => c.CustomerLogins)
                .Include(c => c.Locations)
                .AsQueryable();

            bool searchByCustomerId = false;

            if (string.IsNullOrWhiteSpace(request.Query))
            {
                // skip
            }
            else if (request.Query.Contains('@')) // search by email
            {
                query = query.Where(c => c.CustomerLogins.Any(l =>
                    EF.Functions.Like(l.Email.ToLower(), "%" + request.Query.Replace(" ", "%") + "%")));
            }
            else if (long.TryParse(request.Query, out _) && request.Query.Length > 2)
            {
                searchByCustomerId = true;

                query = query.Where(c => c.Locations.Any(l => l.InvoiceNumber == request.Query));
            }
            else
            {
                query = query.Where(c =>
                    EF.Functions.Like(c.Name, "%" + request.Query.Replace(" ", "%") + "%"));
            }

            query = request.Active switch
            {
                1 => query.Where(x => x.Active == true),
                0 => query.Where(x => x.Active == false),
                _ => query
            };

            if (!string.IsNullOrWhiteSpace(request.LocationsNumber))
            {
                var locationsLimits = request.LocationsNumber.Split('-', StringSplitOptions.RemoveEmptyEntries);

                if (locationsLimits.Length > 1 &&
                    int.TryParse(locationsLimits[0], out int locationsMin) &&
                    int.TryParse(locationsLimits[1], out int locationsMax))
                {
                    // extra COUNT query
                    query = query.Where(c => locationsMin <= c.Locations.Count(l => l.LocationType == LocationType.Physical.ToInt() && l.Status == 2) &&
                                             c.Locations.Count(l => l.LocationType == LocationType.Physical.ToInt() && l.Status == 2) <= locationsMax);
                }
            }

            if (request.SystemOrigin.HasValue)
            {
                query = query.Where(c => c.SystemOrigin == request.SystemOrigin.Value);
            }

            var customers = await query
                .Select(c => CustomerMapper.MapSearchResponse(c))
                .ToListAsync();

            results.AddRange(customers);

            if (searchByCustomerId)
            {
                var customersById = await db.Customers
                    .Include(c => c.CustomerLogins)
                    .Include(c => c.Locations)
                    .Where(x => x.CustomerId == long.Parse(request.Query))
                    .Select(c => CustomerMapper.MapSearchResponse(c))
                    .ToListAsync();

                results.AddRange(customersById);
            }

            return results;
        }



        public async Task<KeyCheckResponse> CheckKey(string key) {
            using var _db = new DB.CPPContext(_options);

            var customer = await _db.Customers.Where(x => x.IntranetKey == key).FirstOrDefaultAsync();

            KeyCheckResponse kcr = new KeyCheckResponse();
            kcr.IsValid = false;

            if (customer != null) {
                kcr.IsValid = true;
                kcr.CustomerId = customer.CustomerId;
                kcr.CustomerName = customer.Name;
            }

            return kcr;
        }

        public async Task<CustomerLogin> AddLoginFromCustomer(long id, CustomerLogin login) {
            using var _db = new DB.CPPContext(_options);

            var existing = _db.CustomerLogins.Where(x => x.Email.ToLower() == login.Email.ToLower()).AsNoTracking().FirstOrDefault();

            if (existing != null) {
                return null;
            }

            var customer = _db.Customers.Where(x => x.CustomerId == id).AsNoTracking().FirstOrDefault();

            DB.Entities.CustomerLogin u = new DB.Entities.CustomerLogin {
                Email = login.Email,
                SendNotifications = login.SendNotifications,
                CustomerId = id,
                Name = login.Name,
                LoginType = login.LoginType,              
                Hash = Security.Crypto.HashPassword(login.NewPassword),
                OldPassword = login.NewPassword
            };

            _db.Add(u);
            await _db.SaveChangesAsync();

            EmailMessage em = new() {
                Type = EmailType.UserCreate,
            };

            em.To = login.Email;

            em.Subject = "OutSolve LaborLawCenter’s Compliance Management Site Info";

            em.Message = LoginEmailTemplate.Generate(login.Email, login.OldPassword);

            await _emailService.SendEmailAsync(em);


            em = new() {
                Type = EmailType.AdminUserCreate,
            };

            em.Subject = "New user created for customer - " + customer.Name;

            em.Message = "<div>The following user has been added by the customer: <br><br>";
            em.Message += "Name: " + login.Name + "<br>";
            em.Message += "Email: " + login.Email + "<br></div>";

            await _emailService.SendEmailAsync(em);

            login.LoginId = u.LoginId;
            return login;
        }


        public async Task<bool> EditLoginFromCustomer(long id, long userId, JsonPatchDocument patch)
        {
            await using var db = new DB.CPPContext(_options);

            var login = await db.CustomerLogins
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.CustomerId == id && x.LoginId == userId);
            if (login == null)
            {
                return false;
            }

            var email = patch.Operations.FirstOrDefault(x => x.path == "/email");
            if (email != null)
            {
                var existing = db.CustomerLogins.FirstOrDefault(x => x.Email.ToLower() == email.value.ToString().ToLower());
                if (existing != null)
                {
                    return false;
                }
            }

            var password = patch.Operations.FirstOrDefault(x => x.path == "/password");
            if (password != null)
            {
                login.Hash = Security.Crypto.HashPassword(password.value.ToString());
                login.OldPassword = password.value.ToString();
                patch.Operations.Remove(password);
            }

            // if operation path starts with /billToEmail
            var billToEmailOperations = patch.Operations.Where(x => x.path.StartsWith("/billToEmail")).ToList();
            if (billToEmailOperations is { Count: > 0 })
            {
                if (login.Customer.CustomerType.ToCustomerTypeEnum() != CustomerType.Outsolve)
                {
                    // todo validation
                    // skipped since Customer entity has many more rules
                    JsonPatchDocument patchCustomer = new(billToEmailOperations, patch.ContractResolver);

                    db.Update(login.Customer);
                    patchCustomer.ApplyTo(login.Customer);
                }

                foreach (var operation in billToEmailOperations)
                {
                    patch.Operations.Remove(operation);
                }
            }

            db.Update(login);
            patch.ApplyTo(login);

            await db.SaveChangesAsync();

            EmailMessage em = new()
            {
                Type = EmailType.AdminUserUpdate,
            };

            em.Subject = "User modified for customer - " + login.Customer.Name;

            em.Message = "<div>The following user has been updated by the customer: <br><br>";
            em.Message += "Name: " + login.Name + "<br>";
            em.Message += "Email: " + login.Email + "<br></div>";

            await _emailService.SendEmailAsync(em);

            return true;
        }

        public async Task<Customer> GetByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Customers
                .Include(x => x.AddressGroups)
                .Include(x => x.Locations)
                .Include(x => x.CustomerLogins)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                .Select(c => CustomerMapper.Map(c))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return c;
        }

        public Customer GetById(long id)
        {
            using var db = new DB.CPPContext(_options);

            var cQuery = db.Customers
                .Include(x => x.AddressGroups)
                .Include(x => x.Locations)
                .Include(x => x.CustomerLogins)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = cQuery
                .Select(c => CustomerMapper.Map(c))
                .AsNoTracking()
                .FirstOrDefault();

            return c;
        }

        public async Task<Customer> GetByIdWithExpirationAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Customers
                .Include(c => c.AddressGroups)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                .Select(c => CustomerMapper.Map(c))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (c == null)
            {
                return null;
            }

            if (c.IsProRated)
            {
                var lQuery = await db.Locations
                    .Where(x => x.CustomerId == id &&
                                x.LocationType == LocationType.Physical.ToInt() &&
                                x.Status == 2)
                    .Select(x => new
                    {
                        x.EndDate
                    })
                    .AsNoTracking()
                    .ToListAsync();

                if (lQuery.Count > 0)
                {
                    var mostUsedDate = lQuery
                        .GroupBy(x => x.EndDate)
                        .OrderByDescending(x => x.Count())
                        .Select(x => x.Key)
                        .FirstOrDefault();
                    c.MostUsedEndDate = mostUsedDate;
                }
            }

            return c;
        }


        public async Task<Customer> GetByIdWithPricingAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var c = await GetByIdAsync(id);
            if (c == null)
            {
                return null;
            }

            c.Pricing = await GetPricingByIdAsync(c);

            return c;
        }


        public async Task<CustomerAccount> GetCustomerAccount(long id, long userId)
        {
            await using var db = new DB.CPPContext(_options);

            var login = await db.CustomerLogins
                .AsNoTracking()
                .Include(c => c.Customer)
                .Where(x => x.CustomerId == id && x.LoginId == userId)
                .Select(x => CreateCustomerAccount(x))
                .FirstOrDefaultAsync();

            return login;
        }

        private static CustomerLogins.CustomerLogin CreateCustomerLogin(DB.Entities.CustomerLogin login) {
            var result = new CustomerLogins.CustomerLogin {
                CustomerId = login.CustomerId,
                LoginId = login.LoginId,
                Email = login.Email,
                Name = login.Name,
                SendNotifications = login.SendNotifications,
                LoginType = login.LoginType,
            };

            return result;
        }

        private static CustomerAccount CreateCustomerAccount(DB.Entities.CustomerLogin login)
        {
            CustomerAccount result = new()
            {
                CustomerId = login.CustomerId,
                LoginId = login.LoginId,
                Email = login.Email,
                Name = login.Name,
                SendNotifications = login.SendNotifications,
                LoginType = login.LoginType,
                BillToEmail = login.Customer.BillToEmail,
                BillToEmailCC1 = login.Customer.BillToEmailCC1,
                BillToEmailCC2 = login.Customer.BillToEmailCC2,
                BillToEmailCC3 = login.Customer.BillToEmailCC3,
                BillToEmailCC4 = login.Customer.BillToEmailCC4,
                BillToEmailCC5 = login.Customer.BillToEmailCC5,
                CustomerType = login.Customer.CustomerType,
            };

            return result;
        }

        public async Task<List<Locations.Location>> GetLocationsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsNoTracking()
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                    .OrderByDescending(x => x.Status)
                    .ToListAsync();

            return c.Select(LocationMapper.Map).ToList();
        }

        public async Task<List<Location>> SearchActiveLocationsAsync(long id, string q)
        {
            await using var db = new DB.CPPContext(_options);

            var query = db.Locations
                .AsNoTracking()
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .Where(x => x.CustomerId == id && x.Status == 2);

            string qSql = $"%{q.Replace(" ", "%")}%";
            query = query.Where(x => EF.Functions.Like(x.Name.ToLower(), qSql) ||
                                     EF.Functions.Like(x.Address1.ToLower(), qSql) ||
                                     EF.Functions.Like(x.City.ToLower(), qSql) ||
                                     EF.Functions.Like(x.Zip.ToLower(), qSql));

            var locations = await query
                .OrderByDescending(x => x.Name)
                .ToListAsync();

            return locations.Select(LocationMapper.Map).ToList();
        }



        public async Task<List<Locations.Location>> GetActiveLocationsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && (x.Status == 2 || x.Status == 1));

            var results = await cQuery
                    .OrderByDescending(x => x.IsBadAddress)
                        .ThenBy(x => x.Status)
                    .AsNoTracking()
                    .ToListAsync();

            return results.Select(LocationMapper.Map).ToList();
        }

        public async Task<List<Locations.Location>> GetBadAddressesByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && x.Status == 2 && x.IsBadAddress == true);

            var results = await cQuery
                    .OrderByDescending(x => x.IsBadAddress)
                        .ThenBy(x => x.Status)
                    .AsNoTracking()
                    .ToListAsync();

            return results.Select(LocationMapper.Map).ToList();
        }

        public async Task<List<Locations.LocationWithReplacements>> GetActiveLocationsWithReplacementsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && (x.Status == 2));

            var results = await cQuery
                    .Select(c => new Locations.LocationWithReplacements {
                        LocationId = c.LocationId,
                        CustomerId = c.CustomerId,
                        HasInitialAddress = c.HasInitialAddress.GetValueOrDefault(),
                        Name = c.Name,
                        Attention = c.Attention,
                        Address1 = c.Address1,
                        Address2 = c.Address2,
                        City = c.City,
                        State = c.State,
                        Zip = c.Zip,
                        Phone = c.Phone,
                        Status = c.Status,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        InvoiceNumber = c.InvoiceNumber,
                        SpecialInstructions = c.SpecialInstructions,
                        CustomCode = c.CustomCode,
                        IsBadAddress = c.IsBadAddress,
                        IsOnHold = (bool)c.IsOnHold,
                        IsRenewalRequested = c.IsRenewalRequested
                    })
                    .OrderByDescending(x => x.IsBadAddress)
                        .ThenBy(x => x.Status)
                    .AsNoTracking()
                    .ToListAsync();


            var replacements = await _db.ReplacementOrders.Where(x => x.CustomerId == id).OrderBy(x => x.ReplacementOrderId).AsNoTracking().ToListAsync();

            foreach(var replacement in replacements) {
                var location = results.Where(x => x.LocationId == replacement.LocationId).FirstOrDefault();

                if(location != null) {
                    location.LastReplacementDate = replacement.RequestDate;
                    location.ReplacementRequestCount += 1;
                }
            }



            return results;
        }


        public async Task<List<Locations.Location>> GetInactiveLocationsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && (x.Status == 0));

            var results = await cQuery
                    .OrderByDescending(x => x.IsBadAddress)
                        .ThenBy(x => x.Status)
                    .AsNoTracking()
                    .ToListAsync();

            return results.Select(LocationMapper.Map).ToList();
        }

        public async Task<List<DB.Entities.Location>> GetLocationsByIdWithItemsAsync(long id, params byte[] statuses)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Locations
                .Include(x => x.LocationItems)
                .Include(x => x.AddressGroup)
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var statusesList = statuses.ToList();
            if (!statusesList.Contains(10))
            {
                cQuery = cQuery.Where(x => statusesList.Contains(x.Status));
            }

            var c = await cQuery
                .AsNoTracking()
                .ToListAsync();

            return c;
        }

        public async Task<List<DB.Entities.Location>> GetSpecificLocationsByIdWithItemsAsync(string locIds) {
            using var _db = new DB.CPPContext(_options);

            List<long> ids = locIds.Split(',').Select(Int64.Parse).ToList();

            var cQuery = _db.Locations
                        .Include(x => x.LocationItems)
                        .Include(x => x.Customer)
                            .ThenInclude(x => x.Pricings)
                        .Include(x => x.Customer)
                            .ThenInclude(x => x.PricingItems)
                        .Include(x => x.AddressGroup)
                        .Where(x => ids.Any(id => id == x.LocationId))
                        .AsQueryable();

            var c = await cQuery
                    .AsNoTracking()
                    .ToListAsync();

            return c;
        }

        public async Task<Locations.Location> GetLocationByIdAsync(long id, long locId) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                        .Include(x => x.LocationItems)
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && x.LocationId == locId);

            var c = await cQuery
                    .Select(c => LocationMapper.Map(c))
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

            return c;
        }

        public async Task<Dashboards.DashboardResult> GetDashboardByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            Dashboards.DashboardResult dr = new Dashboards.DashboardResult();

            dr.ActiveLocations = await GetActiveLocations(id);

            dr.UpcomingShipments = await GetUpcomingShipmentsByIdAsync(id);

            var renewals = await GetUpcomingRenewalsByIdAsync(id);
            if(renewals.Count > 0) {
                dr.HasUpcomingRenewal = true;
            }

            return dr;
        }


        public async Task<int> GetActiveLocations(long id)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.Customer customer = await db.Customers
                .Include(c => c.Locations)
                .Where(c => c.CustomerId == id)
                .FirstOrDefaultAsync();
            if (customer == null)
            {
                return 0;
            }

            List<DB.Entities.Location> expiredLocations = new();
            List<DB.Entities.Location> activeLocations = new();
            List<DB.Entities.Location> eComplianceLocations = new();

            foreach (DB.Entities.Location location in customer.Locations)
            {
                if (location.Status != LocationStatus.Active.ToByte())
                {
                    continue;
                }

                if (location.LocationType == LocationType.Physical.ToInt())
                {
                    if (location.EndDate <= DateTime.Now && location.IsRenewalRequested == false)
                    {
                        expiredLocations.Add(location);
                    }
                    else
                    {
                        activeLocations.Add(location);
                    }
                }
                else
                {
                    eComplianceLocations.Add(location);
                }
            }

            if (expiredLocations.Count == activeLocations.Count && eComplianceLocations.Count == 0)
            {
                return 0;
            }

            return Math.Max(activeLocations.Count, eComplianceLocations.Count);
        }


        public async Task<List<Shipments.UpcomingShipment>> GetUpcomingShipmentsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Shipments
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.ShowOnHomepage == true && x.QtrYear >= DateTime.Now.AddYears(-1).Year).OrderByDescending(x => x.ShipmentId);

            var c = await cQuery
                    .Select(c => new Shipments.UpcomingShipment {
                        Month = c.QtrMonth,
                        Year = c.QtrYear,
                        State = c.QtrState,
                        Reason = c.QtrReason,
                        Description = c.QtrDescription
                    })
                    .AsNoTracking()
                    .ToListAsync();

            c = c.OrderByDescending(x => x.Year).ThenByDescending(x => DateTime.ParseExact(x.Month, "MMMM", CultureInfo.InvariantCulture).Month).ToList();

            return c;
        }

        public async Task<List<Locations.Location>> GetUpcomingRenewalsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && x.Status == 2 && x.EndDate <= DateTime.Now.AddDays(60) && x.EndDate >= DateTime.Now.AddDays(-45) && x.IsRenewalRequested == false);

            var c = await cQuery
                    .AsNoTracking()
                    .OrderBy(c => c.EndDate)
                    .ToListAsync();

            return c.Select(LocationMapper.Map).ToList();
        }

        public async Task<List<DB.Entities.Location>> GetUpcomingRenewalsByIdWithItemsAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.Locations
                .Include(x => x.LocationItems)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.PricingItems)
                .Include(x => x.AddressGroup)
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id && x.Status == 2 && x.EndDate <= DateTime.Now.AddDays(60) && x.EndDate >= DateTime.Now.AddDays(-45) && x.IsRenewalRequested == false);

            var c = await cQuery
                    .AsNoTracking()
                    .ToListAsync();

            return c;
        }


        public async Task<List<ShippedOrder>> GetShippedOrdersByIdAsync(
            long id,
            string locationIds = null,
            string shippedOrderIds = null)
        {
            await using var db = new DB.CPPContext(_options);

            var results = new List<ShippedOrder>();

            var cQuery = db.ShippedOrders
                .Include(x => x.ShippedOrderConfirmation)
                .Include(x => x.Location)
                .Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType))
                .Where(x => x.CustomerId == id &&
                            x.DateProcessed >= DateTime.Now.AddYears(-1) &&
                            x.IsRenewal != true)
                .AsQueryable();

            bool filterByLocations = !string.IsNullOrWhiteSpace(locationIds);
            bool filterByShippedOrders = !string.IsNullOrWhiteSpace(shippedOrderIds);
            bool returnSpecificResults = filterByLocations || filterByShippedOrders;

            if (filterByLocations)
            {
                List<long> ids = new();

                foreach (string s in locationIds.Split(",", StringSplitOptions.RemoveEmptyEntries))
                {
                    if (long.TryParse(s, out long locationId))
                    {
                        ids.Add(locationId);
                    }
                }

                if (ids.Count > 0)
                {
                    cQuery = cQuery.Where(x => ids.Any(i => i == x.LocationId));
                }
            }

            if (filterByShippedOrders)
            {
                List<long> ids = new();

                foreach (string s in shippedOrderIds.Split(",", StringSplitOptions.RemoveEmptyEntries))
                {
                    if (long.TryParse(s, out long orderId))
                    {
                        ids.Add(orderId);
                    }
                }

                if (ids.Count > 0)
                {
                    cQuery = cQuery.Where(x => ids.Any(i => i == x.ShippedOrderId));
                }
            }

            if (!returnSpecificResults)
            {
                cQuery = cQuery
                    .OrderByDescending(x => x.DateProcessed);
            }

            var c = await cQuery
                .AsNoTracking()
                .Select(c => ShippedOrderMapper.Map(c))
                .ToListAsync();

            results.AddRange(c);

            return results;
        }


        public async Task<List<ShippedOrder>> GetShippedOrderDetailsByIdAsync(
            long id,
            long locationId,
            params ShippedOrderType[] orderTypes)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.ShippedOrders
                .Include(x => x.ShippedOrderConfirmation)
                .Include(x => x.ShippedOrderItems)
                .AsQueryable();

            if (orderTypes.Length > 0)
            {
                var orderTypesCasted = orderTypes.Select(t => t.ToInt()).ToList();

                cQuery = cQuery.Where(x => orderTypesCasted.Contains(x.OrderType));
            }
            else
            {
                cQuery = cQuery.Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType));
            }

            cQuery = cQuery.Where(x => x.CustomerId == id && x.LocationId == locationId);

            var c = await cQuery
                .OrderByDescending(x => x.DateProcessed)
                .Select(c => ShippedOrderMapper.Map(c))
                .ToListAsync();

            return c;
        }

        public async Task<List<Locations.Location>> GetShipmentQueueByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.ShipmentQueues
                        .Include(x => x.Location)
                            .ThenInclude(x => x.Customer)
                        .Where(x => x.Location.CustomerId == id && x.IsVerified == false)
                        .AsQueryable();

            var c = await cQuery
                    .Select(c => LocationMapper.Map(c.Location))
                    .AsNoTracking()
                    .ToListAsync();

            c = c.GroupBy(p => p.LocationId)
                .Select(g => g.First())
                .ToList();
            return c;
        }


        public async Task<List<DB.Entities.Location>> GetShipmentQueueByIdWithItemsAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.ShipmentQueues
                        .Include(x => x.Location)
                            .ThenInclude(x => x.Customer)
                                .ThenInclude(c => c.PricingItems)
                        .Include(x => x.Location)
                            .ThenInclude(x => x.Customer)
                                .ThenInclude(c => c.Pricings)
                        .Include(x => x.Location)
                            .ThenInclude(x => x.LocationItems)
                        .Include(x => x.Location)
                            .ThenInclude(x => x.AddressGroup)
                        .Where(x => x.Location.CustomerId == id && x.IsVerified == false)
                        .AsQueryable();

            var c = await cQuery
                    .Select(c => c.Location)
                    .AsNoTracking()
                    .ToListAsync();

            c = c.GroupBy(p => p.LocationId)
                    .Select(g => g.First())
                    .ToList();

            return c;
        }


        public async Task<List<CustomerLogins.CustomerLogin>> GetLoginsByIdAsync(long id, bool withPassword = false) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.CustomerLogins
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                    .Select(c => new CustomerLogins.CustomerLogin {
                        LoginId = c.LoginId,
                        CustomerId = c.CustomerId,
                        Name = c.Name,
                        Email = c.Email,
                        SendNotifications = c.SendNotifications,
                        LoginType = c.LoginType,
                        OldPassword = c.OldPassword
                    })
                    .AsNoTracking()
                    .ToListAsync();

            if (!withPassword) {
                foreach(var login in c) {
                    login.OldPassword = "";
                }
            }


            return c;
        }

        public async Task<List<CustomerEmployeePDFs.CustomerEmployeePDF>> GetEmployeePDFsByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.CustomerEmployeePDFs
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                    .Select(c => new CustomerEmployeePDFs.CustomerEmployeePDF {
                        EmployeePDFId = c.EmployeePDFId,
                        CustomerId = c.CustomerId,
                        Name = c.Name,
                        Email = c.Email,
                        PDFStates = c.PDFStates,
                        PDFStatesSpanish = c.PDFStatesSpanish,
                        RenewalDate = c.RenewalDate
                    })
                    .AsNoTracking()
                    .ToListAsync();

            return c;
        }

        public async Task<CustomerEmployeePDFs.CustomerEmployeePDF> GetEmployeePDFByEmailIdAsync(long id, long emailId) {
            using var _db = new DB.CPPContext(_options);

            var email = await _db.CustomerEmployeePDFs
                        .Where(x => x.CustomerId == id && x.EmployeePDFId == emailId)
                        .Select(c => new CustomerEmployeePDFs.CustomerEmployeePDF {
                            EmployeePDFId = c.EmployeePDFId,
                            CustomerId = c.CustomerId,
                            Name = c.Name,
                            Email = c.Email,
                            PDFStates = c.PDFStates,
                            PDFStatesSpanish = c.PDFStatesSpanish,
                            RenewalDate = c.RenewalDate
                        })
                        .AsNoTracking()
                        .FirstOrDefaultAsync();


            if (email == null)
                return null;

            return email;
        }

        public async Task<bool> EditEmployeePDFFromCustomerAsync(long id, long emailId, JsonPatchDocument patch) {

            using var _db = new DB.CPPContext(_options);

            var ee = await _db.CustomerEmployeePDFs.Where(x => x.CustomerId == id && x.EmployeePDFId == emailId).FirstOrDefaultAsync();

            if (ee == null) {
                return false;
            }

            var email = patch.Operations.Where(x => x.path == "/email").FirstOrDefault();
            if (email != null) {
                var existing = _db.CustomerEmployeePDFs.Where(x => x.Email.ToLower() == email.value.ToString().ToLower()).FirstOrDefault();

                if (existing != null) {
                    return false;
                }
            }

            _db.Update(ee);
            patch.ApplyTo(ee);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteEmployeePDFAsync(long id, long emailId) {
            using var _db = new DB.CPPContext(_options);
            var email = await _db.CustomerEmployeePDFs.Include(x => x.Customer).Where(x => x.EmployeePDFId == emailId && x.CustomerId == id).FirstOrDefaultAsync();

            if (email == null) {
                return false;
            }

            _db.Remove(email);
            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<List<ShippedOrder>> GetRecentShipmentsByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var results = new List<ShippedOrder>();

            var cQuery = db.ShippedOrders
                .Include(x => x.Location)
                .Include(x => x.ShippedOrderConfirmation)
                .Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType))
                .Where(x => x.DateProcessed > DateTime.Now.AddMonths(-6) && x.IsRenewal != true)
                .AsQueryable();

            cQuery = cQuery.Where(x => x.CustomerId == id);

            var c = await cQuery
                .AsNoTracking()
                .OrderByDescending(x => x.DateProcessed)
                .Select(c => ShippedOrderMapper.Map(c))
                .ToListAsync();

            results.AddRange(c);

            return results;
        }


        public async Task<List<Exports.AccountSummary>> AccountSummary(long id) {
            using var _db = new DB.CPPContext(_options);

            List<Exports.AccountSummary> results = new List<Exports.AccountSummary>();

            var customer = await _db.Customers.Where(x => x.CustomerId == id).AsNoTracking().FirstOrDefaultAsync();

            if (customer != null) {
                //get all active locations and location items
                var locations = await _db.Locations.Include(x => x.LocationItems).Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == id && x.Status == 2).AsNoTracking().ToListAsync();
                
                foreach(var loc in locations) {
                    foreach(var item in loc.LocationItems) {
                        Exports.AccountSummary summary = new Exports.AccountSummary {
                            Item = item.Item,
                            Description = item.Description,
                            Quantity = item.Quantity
                        };

                        var exists = results.Where(x => x.Item == summary.Item && x.Description == summary.Description).FirstOrDefault();

                        if(exists != null) {
                            exists.Quantity += summary.Quantity;
                        }
                        else {
                            results.Add(summary);
                        }
                    }
                }
            }

            results = results.OrderBy(x => x.Item).ThenBy(x => x.Description).ToList();

            return results;
        }




        public async Task<Pricing.Pricing> GetPricingByIdAsync(Customer customer)
        {
            await using var db = new DB.CPPContext(_options);

            var pQuery = db.Pricings
                            .Where(x => x.CustomerId == customer.CustomerId)
                            .AsNoTracking()
                            .AsQueryable();

            var pricing = await pQuery
                .Select(p => new Pricing.Pricing
                {
                    PricingId = p.PricingId,
                    CustomerId = p.CustomerId,
                    Fed1yr = p.Fed1yr,
                    Cpp501yr = p.Cpp501yr,
                    Cpp601yr = p.Cpp601yr,
                    Cpp801yr = p.Cpp801yr,
                    Fed2yr = p.Fed2yr,
                    Cpp502yr = p.Cpp502yr,
                    Cpp602yr = p.Cpp602yr,
                    Cpp802yr = p.Cpp802yr,
                    Fed3yr = p.Fed3yr,
                    Cpp503yr = p.Cpp503yr,
                    Cpp603yr = p.Cpp603yr,
                    Cpp803yr = p.Cpp803yr,
                    NewOrderShippingCost = p.NewOrderShippingCost,
                    ReplacementShippingCost = p.ReplacementShippingCost,
                    Preorder = p.Preorder,
                    PreOrderShippingCost = p.PreOrderShippingCost,
                    CanadianShippingCost = p.CanadianShippingCost,
                    CanadianRevisionCost = p.CanadianRevisionCost,
                    EComplianceSingle = p.EComplianceSingle,
                    EComplianceAllUS = p.EComplianceAllUS,
                    EComplianceAllCA = p.EComplianceAllCA,
                    Replacement50 = p.Replacement50
                })
                .FirstOrDefaultAsync();

            if (pricing == null)
            {
                return new();
            }

            var query =
                from pricingItem in db.PricingItems
                join item in db.Items on pricingItem.Name equals item.Name
                where pricingItem.CustomerId == customer.CustomerId
                select new PricingItem
                {
                    PricingItemId = pricingItem.PricingItemId,
                    CustomerId = pricingItem.CustomerId,
                    Name = pricingItem.Name,
                    Price = pricingItem.Price,
                    Description = item.Description
                };

            var items = await query.AsNoTracking().ToListAsync();
            pricing.Items = items;
            
            var historyQuery = db.PricingHistories
                .Where(x => x.CustomerId == customer.CustomerId)
                .OrderByDescending(x => x.DateChanged)
                .AsNoTracking()
                .AsQueryable();

            pricing.PricingHistories = historyQuery
                .Select(h => new PricingHistory
                {
                    PricingHistoryId = h.PricingHistoryId,
                    CustomerId = h.CustomerId,
                    Name = h.Name,
                    OldPrice = h.OldPrice,
                    NewPrice = h.NewPrice,
                    DateChanged = h.DateChanged
                })
                .ToList();

            pricing.ProratedPrices = PricingHelper.GetProratedPrices(customer, pricing);

            return pricing;
        }

        public async Task<Customer> Add(Customer customer, LocationRepo locationRepo) {
            using var _db = new DB.CPPContext(_options);

            var existing = _db.CustomerLogins.Where(x => x.Email.ToLower() == customer.InitialUserEmail.ToLower()).FirstOrDefault();

            if (existing != null) {
                return null;
            }

            var c = CustomerMapper.Map(customer);
            c.Active = true;
            c.DateCreated = DateTime.Now;
            c.DateModified = DateTime.Now;

            _db.Add(c);
            await _db.SaveChangesAsync();

            DB.Entities.CustomerLogin login = new DB.Entities.CustomerLogin() {
                Name = customer.InitialUserName,
                Email = customer.InitialUserEmail,
                CustomerId = c.CustomerId,
                LoginType = 1,
                SendNotifications = true,
                Hash = Security.Crypto.HashPassword(customer.InitialUserPassword),
                OldPassword = customer.InitialUserPassword
            };

            _db.Add(login);
            await _db.SaveChangesAsync();


            EmailMessage em = new() {
                Type = EmailType.UserCreate,
            };

            em.To = login.Email;

            em.Subject = "OutSolve LaborLawCenter’s Compliance Management Site Info";

            em.Message = LoginEmailTemplate.Generate(login.Email, login.OldPassword);

            await _emailService.SendEmailAsync(em);


            customer.CustomerId = c.CustomerId;

            if(customer.InitialLocations.Count > 0) {
                foreach(var loc in customer.InitialLocations) {
                    loc.Data.CPPCustId = customer.CustomerId.ToString();
                }

                var locationsUpload = await locationRepo.ProcessFromUpload(customer.InitialLocations);

                if (customer.UploadPricing)
                {
                    var pricingUpload = await locationRepo.ProcessPricingFromUpload(customer.InitialLocations);
                }
            }
            return customer;
        }

        public async Task<Pricing.Pricing> UpdatePricing(Pricing.Pricing pricing) {
            using var _db = new DB.CPPContext(_options);

            var customer = await _db.Customers.Where(x => x.CustomerId == pricing.CustomerId).FirstOrDefaultAsync();

            if (customer == null) {
                return null;
            }


            using var transaction = _db.Database.BeginTransaction();

            var mainPricing = await _db.Pricings.Where(x => x.CustomerId == pricing.CustomerId).FirstOrDefaultAsync();
            var itemPricing = await _db.PricingItems.Where(x => x.CustomerId == pricing.CustomerId).ToListAsync();

            if(mainPricing != null) {
                if (itemPricing?.Count > 0) {
                    _db.RemoveRange(itemPricing);
                }
                _db.Remove(mainPricing);

                await _db.SaveChangesAsync();
            }

            var newMainPricing = new DB.Entities.Pricing() {
                CustomerId = pricing.CustomerId,
                Fed1yr = pricing.Fed1yr,
                Cpp501yr = pricing.Cpp501yr,
                Cpp601yr = pricing.Cpp601yr,
                Cpp801yr = pricing.Cpp801yr,
                Fed2yr = pricing.Fed2yr,
                Cpp502yr = pricing.Cpp502yr,
                Cpp602yr = pricing.Cpp602yr,
                Cpp802yr = pricing.Cpp802yr,
                Fed3yr = pricing.Fed3yr,
                Cpp503yr = pricing.Cpp503yr,
                Cpp603yr = pricing.Cpp603yr,
                Cpp803yr = pricing.Cpp803yr,
                NewOrderShippingCost = pricing.NewOrderShippingCost,
                ReplacementShippingCost = pricing.ReplacementShippingCost,
                Preorder = pricing.Preorder,
                PreOrderShippingCost = pricing.PreOrderShippingCost,
                CanadianShippingCost = pricing.CanadianShippingCost,
                CanadianRevisionCost = pricing.CanadianRevisionCost,
                EComplianceSingle = pricing.EComplianceSingle,
                EComplianceAllUS = pricing.EComplianceAllUS,
                EComplianceAllCA = pricing.EComplianceAllCA,
                Replacement50 = pricing.Replacement50
            };
            _db.Add(newMainPricing);
            AddPricingHistoryForMain(_db, mainPricing, newMainPricing);

            var newItems = new List<DB.Entities.PricingItem>();
            foreach(var item in pricing.Items) {
                var newItemPricing = new DB.Entities.PricingItem() {
                    CustomerId = pricing.CustomerId,
                    Name = item.Name,
                    Price = item.Price
                };
                newItems.Add(newItemPricing);
            }

            if (newItems.Count > 0) {
                _db.AddRange(newItems);
            }
            AddPricingHistoryForItem(_db, itemPricing, newItems);

            await _db.SaveChangesAsync();

            transaction.Commit();

            CacheHelper.Reset(CacheKeys.PricingItems);

            return pricing;
        }

        private void AddPricingHistoryForMain(DB.CPPContext _db, DB.Entities.Pricing? oldPricing, DB.Entities.Pricing? newPricing)
        {
            if (oldPricing == null || newPricing == null)
            {
                return;
            }
            
            if (oldPricing.Fed1yr != newPricing.Fed1yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "1CPP FED",
                    OldPrice = oldPricing.Fed1yr,
                    NewPrice = newPricing.Fed1yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp501yr != newPricing.Cpp501yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "1CPP 50",
                    OldPrice = oldPricing.Cpp501yr,
                    NewPrice = newPricing.Cpp501yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp601yr != newPricing.Cpp601yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "1CPP 60",
                    OldPrice = oldPricing.Cpp601yr,
                    NewPrice = newPricing.Cpp601yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp801yr != newPricing.Cpp801yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "1CPP 80",
                    OldPrice = oldPricing.Cpp801yr,
                    NewPrice = newPricing.Cpp801yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Fed2yr != newPricing.Fed2yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "2CPP FED",
                    OldPrice = oldPricing.Fed2yr,
                    NewPrice = newPricing.Fed2yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp502yr != newPricing.Cpp502yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "2CPP 50",
                    OldPrice = oldPricing.Cpp502yr,
                    NewPrice = newPricing.Cpp502yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp602yr != newPricing.Cpp602yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "2CPP 60",
                    OldPrice = oldPricing.Cpp602yr,
                    NewPrice = newPricing.Cpp602yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp802yr != newPricing.Cpp802yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "2CPP 80",
                    OldPrice = oldPricing.Cpp802yr,
                    NewPrice = newPricing.Cpp802yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Fed3yr != newPricing.Fed3yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "3CPP FED",
                    OldPrice = oldPricing.Fed3yr,
                    NewPrice = newPricing.Fed3yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp503yr != newPricing.Cpp503yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "3CPP 50",
                    OldPrice = oldPricing.Cpp503yr,
                    NewPrice = newPricing.Cpp503yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp603yr != newPricing.Cpp603yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "3CPP 60",
                    OldPrice = oldPricing.Cpp603yr,
                    NewPrice = newPricing.Cpp603yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Cpp803yr != newPricing.Cpp803yr)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "3CPP 80",
                    OldPrice = oldPricing.Cpp803yr,
                    NewPrice = newPricing.Cpp803yr,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.NewOrderShippingCost != newPricing.NewOrderShippingCost)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "New Order Shipping Cost",
                    OldPrice = oldPricing.NewOrderShippingCost,
                    NewPrice = newPricing.NewOrderShippingCost,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.ReplacementShippingCost != newPricing.ReplacementShippingCost)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "Replacement Shipping Cost",
                    OldPrice = oldPricing.ReplacementShippingCost,
                    NewPrice = newPricing.ReplacementShippingCost,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.Preorder != newPricing.Preorder)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "Preorder",
                    OldPrice = oldPricing.Preorder,
                    NewPrice = newPricing.Preorder,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.PreOrderShippingCost != newPricing.PreOrderShippingCost)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "PreOrder Shipping Cost",
                    OldPrice = oldPricing.PreOrderShippingCost,
                    NewPrice = newPricing.PreOrderShippingCost,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.CanadianShippingCost != newPricing.CanadianShippingCost)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "Canadian Shipping Cost",
                    OldPrice = oldPricing.CanadianShippingCost,
                    NewPrice = newPricing.CanadianShippingCost,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.EComplianceSingle != newPricing.EComplianceSingle)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "ECompliance Single",
                    OldPrice = oldPricing.EComplianceSingle,
                    NewPrice = newPricing.EComplianceSingle,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.EComplianceAllUS != newPricing.EComplianceAllUS)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "ECompliance All US",
                    OldPrice = oldPricing.EComplianceAllUS,
                    NewPrice = newPricing.EComplianceAllUS,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
            if (oldPricing.EComplianceAllCA != newPricing.EComplianceAllCA)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "ECompliance All CA",
                    OldPrice = oldPricing.EComplianceAllCA,
                    NewPrice = newPricing.EComplianceAllCA,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }

            if (oldPricing.Replacement50 != newPricing.Replacement50)
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = oldPricing.CustomerId,
                    Name = "Replacement 50",
                    OldPrice = oldPricing.Replacement50,
                    NewPrice = newPricing.Replacement50,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            }
        }
        
        private void AddPricingHistoryForItem(DB.CPPContext _db, IList<DB.Entities.PricingItem> oldItems, IList<DB.Entities.PricingItem> newItems)
        {
            if (oldItems == null || newItems == null)
            {
                return;
            }
            // process all new items

            var updatedItems = new List<DB.Entities.PricingItem>();
            foreach (var newItem in newItems)
            {
                var oldItem = oldItems.FirstOrDefault(x => x.Name == newItem.Name);
                
                if (oldItem != null && oldItem.Price == newItem.Price)
                {
                    updatedItems.Add(oldItem);
                    
                    continue;
                }

                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = newItem.CustomerId,
                    Name = newItem.Name,
                    OldPrice = oldItem?.Price ?? 0,
                    NewPrice = newItem.Price,
                    DateChanged = DateTime.Now
                };
                
                updatedItems.Add(oldItem);

                _db.Add(update);
            }
            oldItems.Where(x => !updatedItems.Contains(x)).ToList().ForEach(x =>
            {
                var update = new DB.Entities.PricingHistory
                {
                    CustomerId = x.CustomerId,
                    Name = x.Name,
                    OldPrice = x.Price,
                    NewPrice = 0,
                    DateChanged = DateTime.Now
                };
                _db.Add(update);
            });
        }

        public async Task<EmployeePDFEmail> UpdateEmployeePDFEmail(EmployeePDFEmail email) {
            using var _db = new DB.CPPContext(_options);

            var customer = await _db.Customers.Where(x => x.CustomerId == email.CustomerId).FirstOrDefaultAsync();

            if (customer == null) {
                return null;
            }

            customer.EmployeePDFEmail = email.EmailText;
            _db.Update(customer);

            await _db.SaveChangesAsync();

            return email;
        }

        public async Task<bool> Update(long id, JsonPatchDocument patch) {

            using var _db = new DB.CPPContext(_options);

            var customer = await _db.Customers.Where(x => x.CustomerId == id).FirstOrDefaultAsync();

            if (customer == null) {
                return false;
            }
            
            patch.ApplyTo(customer);
            var customerData = CustomerMapper.Map(customer);
            // required for validation
            customerData.InitialUserName = customer.CustomerLogins.FirstOrDefault()?.Name ?? "empty";
            customerData.InitialUserEmail = customer.CustomerLogins.FirstOrDefault()?.Email ?? "empty";
            customerData.InitialUserPassword = "empty";

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(customerData, serviceProvider: null, items: null);
            var isValid = Validator.TryValidateObject(customerData, validationContext, validationResults, validateAllProperties: true);

            if (!isValid) {
               return false;
            }

            customer.DateModified = DateTime.Now;

            _db.Update(customer);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateSystemOrigin(long id)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.Customer customer =
                await db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
            {
                return false;
            }

            customer.SystemOrigin = customer.SystemOrigin.ToSystemOriginEnum() switch
            {
                SystemOrigin.CPP => SystemOrigin.Multi.ToInt(),
                SystemOrigin.Multi => SystemOrigin.CPP.ToInt(),
                _ => customer.SystemOrigin
            };

            db.Update(customer);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Reactivate(long id) {

            using var _db = new DB.CPPContext(_options);
            var customer = await _db.Customers.Where(x => x.CustomerId == id).FirstOrDefaultAsync();

            if (customer == null) {
                return false;
            }

            customer.DateModified = DateTime.Now;
            customer.Active = true;
            customer.DateInactive = null;
            _db.Update(customer);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Delete(long id) {

            using var _db = new DB.CPPContext(_options);
            var customer = await _db.Customers.Where(x => x.CustomerId == id).FirstOrDefaultAsync();

            if (customer == null) {
                return false;
            }

            customer.DateModified = DateTime.Now;
            customer.Active = false;
            customer.DateInactive = DateTime.Now;
            _db.Update(customer);

            var locations = await _db.Locations.Where(x => x.LocationType == LocationType.Physical.ToInt() && x.CustomerId == id).ToListAsync();

            foreach(var l in locations) {
                l.DateModifed = DateTime.Now;
                l.Status = 0;
                l.IsBadAddress = false;

                _db.Update(l);
            }

            await _db.SaveChangesAsync();



            return true;
        }


        public async Task<bool> DeleteLogin(long id, long loginId) {
            using var _db = new DB.CPPContext(_options);
            var login = await _db.CustomerLogins.Include(x => x.Customer).Where(x => x.LoginId == loginId && x.CustomerId == id).FirstOrDefaultAsync();

            if (login == null) {
                return false;
            }

            _db.Remove(login);
            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<string> GetInvoiceData(long customerId, bool invoice, DateTime? startDate, DateTime? endDate) {
            using var _db = new DB.CPPContext(_options);

            var customerQuery = _db.Customers
                                        .Include(x => x.Pricings)
                                        .Include(x => x.PricingItems)
                                        .Include(x => x.CustomerLogins.Where(x => x.LoginType == 1))
                                        .Where(x => x.CustomerId == customerId)
                                        .AsNoTracking()
                                        .AsQueryable();

            if(startDate == null && endDate == null) {
                customerQuery = customerQuery.Include(x => x.Locations.Where(x => x.LocationType == LocationType.Physical.ToInt() && x.Status == 2))
                                                .ThenInclude(x => x.LocationItems);
            }
            else {
                customerQuery = customerQuery.Include(x => x.Locations.Where(x => x.LocationType == LocationType.Physical.ToInt() && x.Status == 2 && 
                                                            x.EndDate >= ((DateTime)startDate).Date && 
                                                            x.EndDate <= ((DateTime)endDate).Date))
                                                .ThenInclude(x => x.LocationItems);
            }

            var customer = await customerQuery.FirstOrDefaultAsync();

            if (customer == null) {
                throw new ArgumentException("Unable to find customer in database");
            }

            var number = "";

            var system = await _db.Systems.FirstOrDefaultAsync();

            if (!invoice) { //generate quote
                system.QuoteNumber += 1;
                number = system.QuoteNumber + "AB";
            }
            else {
                system.InvoiceNumber += 1;
                number = system.InvoiceNumber + "A";

            }
            _db.Update(system);
            _ = await _db.SaveChangesAsync();


            var invoiceData = new InvoiceDataTemplate();
            invoiceData.Header.IsInvoice = invoice;
            invoiceData.Header.Number = number;
            invoiceData.Header.SpecialInstructions = "";
            invoiceData.Header.Term = 30;

            invoiceData.BillTo.Name = customer.Name;
            invoiceData.BillTo.Attention = customer.CustomerLogins.FirstOrDefault().Name;
            invoiceData.BillTo.Email = customer.CustomerLogins.FirstOrDefault().Email;


            List<Exports.AccountSummary> acctSummary = new List<Exports.AccountSummary>();
            foreach (var loc in customer.Locations) {
                foreach (var item in loc.LocationItems) {
                    Exports.AccountSummary summary = new Exports.AccountSummary {
                        Item = item.Item,
                        Description = item.Description,
                        Quantity = item.Quantity
                    };

                    var exists = acctSummary.Where(x => x.Item == summary.Item && x.Description == summary.Description).FirstOrDefault();

                    if (exists != null) {
                        exists.Quantity += summary.Quantity;
                    }
                    else {
                        acctSummary.Add(summary);
                    }
                }
            }
            acctSummary = acctSummary.OrderBy(x => x.Item).ThenBy(x => x.Description).ToList();

            var subtotal = 0m;

            var fedPricing = await _db.ItemGroups
                                        .Include(x => x.ItemGroupMappings)
                                            .ThenInclude(x => x.Item)
                                        .Where(x => x.Name == "Federal Contractors")
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync();


            if (fedPricing == null) {
                throw new ArgumentException("Federal Contractors group has been renamed or removed");
            }

            var fedItems = new List<string>();

            foreach(var i in fedPricing.ItemGroupMappings) {
                fedItems.Add(i.Item.Name);
            }

            foreach(var summary in acctSummary) {
                InvoiceItem ii = new InvoiceItem();
                ii.ItemNumber = summary.Item;
                ii.Description = summary.Description;
                ii.Quantity = summary.Quantity;

                //get custom price
                var customPrice = customer.PricingItems.Where(x => x.Name == summary.Item).FirstOrDefault();

                if(customPrice != null) {
                    ii.UnitPrice = customPrice.Price;
                    ii.Total = customPrice.Price * summary.Quantity;
                }
                else {
                    var pricing = customer.Pricings.FirstOrDefault();

                    if(pricing == null) {
                        throw new ArgumentException("Pricing is not setup for this customer");
                    }

                    var sumPrice = 0m;

                    // is it in fed group?
                    if (fedItems.Contains(summary.Item)){
                        //sumPrice = pricing.FedPricing;
                    }
                    else {
                        var planType = summary.Item.Substring(0, 3);

                        if (planType == "1CP") {
                            //sumPrice = pricing.CPP1Pricing;
                        }
                        else if (planType == "2CP") {
                            //sumPrice = pricing.CPP2Pricing;
                        }
                        else if (planType == "3CP") {
                            //sumPrice = pricing.CPP3Pricing;
                        }
                        else if (planType == "5CP") {
                            //sumPrice = pricing.CPP5Pricing;
                        }
                    }

                    ii.UnitPrice = sumPrice;
                    ii.Total = sumPrice * summary.Quantity;
                }

                subtotal += ii.Total;

                if(ii.ItemNumber.StartsWith("FED") && ii.UnitPrice == 0m) {
                    //dont put this on the quote/invoice
                }
                else {
                    invoiceData.Products.Add(ii);
                }
            }


            //calculate any telecommute posters
            if(customer.TelecommuteRenewalDate != null && customer.TelecommuteRenewalDate <= endDate) {
                var statesEnglish = customer.TelecommuteStates?.Split(",");
                var statesSpanish = customer.TelecommuteStatesSpanish?.Split(",");
                var provincesEnglish = customer.TelecommuteProvinces?.Split(",");
                var provincesFrench = customer.TelecommuteProvincesFrench?.Split(",");

                if (statesEnglish != null) {
                    foreach (var state in statesEnglish) {
                        InvoiceItem ii = new InvoiceItem {
                            ItemNumber = "EC" + state + "50",
                            Description = "Telecommute Digital Poster - " + state,
                            Quantity = 1,
                            UnitPrice = 24.95m
                        };

                        ii.Total = ii.UnitPrice * ii.Quantity;
                        subtotal += ii.Total;

                        invoiceData.Products.Add(ii);
                    }
                }

                if (statesSpanish != null) {
                    foreach (var state in statesSpanish) {
                        InvoiceItem ii = new InvoiceItem {
                            ItemNumber = "EC" + state + "50SP",
                            Description = "Telecommute Digital Poster - " + state + " - Spanish",
                            Quantity = 1,
                            UnitPrice = 24.95m
                        };

                        ii.Total = ii.UnitPrice * ii.Quantity;
                        subtotal += ii.Total;

                        invoiceData.Products.Add(ii);
                    }
                }

                if (provincesEnglish != null) {
                    foreach (var state in provincesEnglish) {
                        InvoiceItem ii = new InvoiceItem {
                            ItemNumber = "EC" + state + "50",
                            Description = "Telecommute Digital Poster - " + state,
                            Quantity = 1,
                            UnitPrice = 24.95m
                        };

                        ii.Total = ii.UnitPrice * ii.Quantity;
                        subtotal += ii.Total;

                        invoiceData.Products.Add(ii);
                    }
                }

                if (provincesFrench != null) {
                    foreach (var state in provincesFrench) {
                        InvoiceItem ii = new InvoiceItem {
                            ItemNumber = "EC" + state + "50FR",
                            Description = "Telecommute Digital Poster - " + state + " - French",
                            Quantity = 1,
                            UnitPrice = 24.95m
                        };

                        ii.Total = ii.UnitPrice * ii.Quantity;
                        subtotal += ii.Total;

                        invoiceData.Products.Add(ii);
                    }
                }
            }

            invoiceData.Totals.Shipping = 0;
            invoiceData.Totals.SalesTax = 0;
            invoiceData.Totals.Subtotal = subtotal;
            invoiceData.Totals.Total = subtotal;

            var serializeOptions = new JsonSerializerOptions {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(invoiceData, serializeOptions);
        }

        public async Task<QuickBooksCustomerResult> ProcessQuickBooksUpload(List<QuickBooksCustomerValidated> records)
        {
            var results = new QuickBooksCustomerResult();
            var billingTerms = await _lookupsRepo.BillingTerms();
            var shippingMethods = _lookupsRepo.ShippingMethods();
            var installmentFrequencies = _lookupsRepo.InstallmentFrequency();

            foreach (var item in records) {
                using var _db = new DB.CPPContext(_options);

                var customer = await _db.Customers.Include(x => x.Pricings).Where(x => x.CustomerId == item.CPPCustId).FirstOrDefaultAsync();

                if (customer == null) {

                    continue;
                }

                customer.BillToEmail = item.BillToEmail;
                customer.BillToEmailCC1 = item.EmailCC1;
                customer.BillToEmailCC2 = item.EmailCC2;
                customer.BillToEmailCC3 = item.EmailCC3;
                customer.BillToEmailCC4 = item.EmailCC4;
                customer.BillToEmailCC5 = item.EmailCC5;
                
                customer.ManualUpload = item.ManualUpload == "Yes" ? true : false;
                customer.ConsolidatedByLocation = item.ByLocation == "Yes" ? true : false;
                customer.ConsolidatedByAddressGroup = item.ByAddressGroup == "Yes" ? true : false;
                customer.ConsolidatedByPurchaseOrder = item.ByPurchaseOrder == "Yes" ? true : false;
                
                customer.BillingTermId = int.TryParse(billingTerms.FirstOrDefault(m => m.Description == item.TermsCode)?.Value, out var k) ? k : 0;
                customer.DefaultShippingCarrier = shippingMethods.FirstOrDefault(m => m.Text == item.ShipMethod)?.Value;
                customer.InstallmentFrequency = int.TryParse(installmentFrequencies.FirstOrDefault(m => m.Text == item.InstallmentFrequency)?.Value, out var j) ? j : null;
                customer.InvoiceFrequency = item.InstallmentFrequency.ToInvoiceFrequencyEnum().ToByte();
                
                _db.Update(customer);
                await _db.SaveChangesAsync();

                results.RecordsUpdated += 1;
            }

            return results;
        }
        
        public async Task<QuickBooksCustomerResult> ProcessQuickBooksNotesUpload(List<QuickBooksNotesValidated> records)
        {
            var results = new QuickBooksCustomerResult();
            
            foreach (var item in records) {
                using var _db = new DB.CPPContext(_options);

                var customer = await _db.Customers.Include(x => x.Pricings).Where(x => x.CustomerId == item.CPPCustId).FirstOrDefaultAsync();

                if (customer == null) {

                    continue;
                }

                if (!string.IsNullOrWhiteSpace(item.Notes))
                {
                    customer.Notes = customer.Notes + "\n \n" + item.Notes;
                    
                    _db.Update(customer);
                    results.RecordsUpdated += 1;
                }
                
                await _db.SaveChangesAsync();
            }

            return results;
        }

        public async Task<UploadResult> ProcessFromUpload(List<ValidationContainer<CustomerUpload>> records)
        {
            using var _db = new DB.CPPContext(_options);
            var result = new UploadResult();

            foreach (var record in records)
            {
                using (var transaction = await _db.Database.BeginTransactionAsync())
                {
                    try
                    {
                        var customerUpload = record.Data;
                        var customer = CustomerMapper.Map(customerUpload,
                            _lookupsRepo.ShippingMethods(),
                            await _lookupsRepo.BillingTerms(),
                            _lookupsRepo.InstallmentFrequency()
                        );
                        customer.DateCreated = DateTime.Now;
                        customer.DateModified = DateTime.Now;

                        _db.Add(customer);
                        await _db.SaveChangesAsync();

                        DB.Entities.CustomerLogin login = new DB.Entities.CustomerLogin()
                        {
                            Name = customerUpload.LoginName,
                            Email = customerUpload.LoginEmail,
                            CustomerId = customer.CustomerId,
                            LoginType = 1,
                            SendNotifications = true,
                            Hash = Security.Crypto.HashPassword(customerUpload.LoginPassword),
                            OldPassword = customerUpload.LoginPassword
                        };

                        _db.Add(login);
                        await _db.SaveChangesAsync();

                        var newMainPricing = new DB.Entities.Pricing()
                        {
                            CustomerId = customer.CustomerId,
                            Cpp501yr = customerUpload.Pricing1CPP50 ?? 0,
                            Cpp502yr = customerUpload.Pricing2CPP50 ?? 0,
                            Cpp503yr = customerUpload.Pricing3CPP50 ?? 0,
                            NewOrderShippingCost = customerUpload.PricingNewOrderShippingCost ?? 0,
                            EComplianceSingle = customerUpload.PricingEcomplianceSingle ?? 0,
                            EComplianceAllUS = customerUpload.PricingEcomplianceAllUS ?? 0,
                        };
                        _db.Add(newMainPricing);
                        await _db.SaveChangesAsync();
                        
                        transaction.Commit();

                        result.RecordsAdded += 1;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return result;
        }
    }
}
