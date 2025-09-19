using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Customers;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Lookups
{
    public class LookupsRepo
    {
        private DbContextOptions<DB.CPPContext> _options;

        public LookupsRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<Generic.LookupItem>> Customers(SystemOrigin? systemOrigin = null)
        {
            await using var db = new DB.CPPContext(_options);

            var list = await db.Customers
                .Where(x => x.Active &&
                            (!systemOrigin.HasValue || x.SystemOrigin == systemOrigin.Value.ToInt()))
                .OrderBy(x => x.Name)
                .Select(x => new Generic.LookupItem
                {
                    Text = x.Name,
                    Value = x.CustomerId.ToString()
                })
                .AsNoTracking()
                .ToListAsync();

            return list;
        }

        public async Task<List<Generic.LookupItem>> Roles() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Roles.Where(x => x.RoleId != 1).Select(x => new Generic.LookupItem {
               Text = x.Name,
               Value = x.RoleId.ToString()
            }).AsNoTracking().ToListAsync();

            return list;
        }


        public async Task<List<Generic.LookupItem>> SalesReps() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Customers.Where(x => x.Active && x.SalesRep != null).Select(x => new Generic.LookupItem {
                Text = x.SalesRep,
                Value = x.SalesRep
            }).Distinct().AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Generic.LookupItem>> Items() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Items.OrderBy(x => x.Name).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.ItemId.ToString(),
                Description = x.Description
            }).AsNoTracking().ToListAsync();

            return list;
        }
        
        public async Task<List<Generic.LookupItem>> ItemPrices() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Items.Where(x => x.DefaultPrice != null).OrderBy(x => x.Name).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.DefaultPrice.ToString(),
            }).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Generic.LookupItem>> MultiOrderItems() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.MultiOrderItems.OrderBy(x => x.Name).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.ItemId.ToString(),
                Description = x.Description
            }).AsNoTracking().ToListAsync();

            return list;
        }
        
        public async Task<List<Generic.LookupItem>> MultiOrderItemPrices() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.MultiOrderItems.Where(x => x.DefaultPrice != null).OrderBy(x => x.Name).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.DefaultPrice.ToString(),
            }).AsNoTracking().ToListAsync();

            return list;
        }


        public async Task<List<Generic.LookupItem>> ItemGroups() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.ItemGroups.OrderBy(x => x.Name).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.ItemGroupId.ToString(),
                Description = x.Description
                
            }).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Generic.LookupItem>> BillingTerms()
        {
            await using var db = new DB.CPPContext(_options);

            return await db.BillingTerms
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .Select(x => new Generic.LookupItem
                {
                    Text = x.Name,
                    Value = x.BillingTermId.ToString(),
                    Description = x.Key
                })
                .ToListAsync();
        }

        public async Task<List<Generic.LookupItem>> Shipments() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Shipments.OrderByDescending(x => x.LastRunDate).Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.ShipmentId.ToString(),
                Description = x.Description
            }).AsNoTracking().ToListAsync();

            return list;
        }

        public List<Generic.LookupItem> ShippingProviders()
        {
            var list = new List<Generic.LookupItem>();

            var usps = new Generic.LookupItem
            {
                Text = "USPS",
                Value = "USPS"
            };
            list.Add(usps);

            var fedex = new Generic.LookupItem
            {
                Text = "FedEx",
                Value = "FedEx"
            };
            list.Add(fedex);

            return list;
        }

        public List<Generic.LookupItem> ShippingMethods() {
            var list = new List<Generic.LookupItem>();

            list.Add(new Generic.LookupItem {
                Text = "FedEx - 2 Day",
                Value = "fedex_2-day"
            });
            list.Add(new Generic.LookupItem {
                Text = "FedEx - Express Saver",
                Value = "fedex_express-saver"
            });
            list.Add(new Generic.LookupItem {
                Text = "FedEx - Ground",
                Value = "fedex_ground"
            });
            list.Add(new Generic.LookupItem {
                Text = "FedEx - Smart Post",
                Value = "fedex_smart-post"
            });
            list.Add(new Generic.LookupItem {
                Text = "FedEx - Standard Overnight",
                Value = "fedex_standard-overnight"
            });
            list.Add(new Generic.LookupItem {
                Text = "UPS Ground",
                Value = "ups_ground"
            });
            list.Add(new Generic.LookupItem {
                Text = "UPS Next Day Air",
                Value = "ups_next-day-air"
            });
            list.Add(new Generic.LookupItem {
                Text = "UPS Second Day Air",
                Value = "ups_second-day-air"
            });
            list.Add(new Generic.LookupItem {
                Text = "UPS Three-Day Select",
                Value = "ups_three-day-select"
            });
            list.Add(new Generic.LookupItem {
                Text = "United States Postal Service - First-Class Package Service - Retail",
                Value = "usps_first-class-package-service-retail"
            });
            list.Add(new Generic.LookupItem {
                Text = "United States Postal Service - Priority Mail",
                Value = "usps_priority-mail"
            });
            list.Add(new Generic.LookupItem {
                Text = "United States Postal Service - USPS Ground Advantage",
                Value = "usps_ground-advantage"
            });

            return list;
        }

        public List<Generic.LookupItem> SiteStatuses() {
            var list = new List<Generic.LookupItem>();

            var status1 = new Generic.LookupItem {
                Text = "Active",
                Value = "2"
            };

            list.Add(status1);

            var status2 = new Generic.LookupItem {
                Text = "Inactive",
                Value = "0"
            };

            list.Add(status2);

            var status6 = new Generic.LookupItem {
                Text = "New",
                Value = "1"
            };

            list.Add(status6);

            var status7 = new Generic.LookupItem {
                Text = "Did Not Renew",
                Value = "3"
            };

            list.Add(status7);


            return list;
        }


        public List<Generic.LookupItem> PlanYears() {
            var list = new List<Generic.LookupItem>();

            var status1 = new Generic.LookupItem {
                Text = "1",
                Value = "1"
            };

            list.Add(status1);

            var status2 = new Generic.LookupItem {
                Text = "2",
                Value = "2"
            };

            list.Add(status2);

            var status3 = new Generic.LookupItem {
                Text = "3",
                Value = "3"
            };

            list.Add(status3);

            //var status4 = new Generic.LookupItem {
            //    Text = "4",
            //    Value = "4"
            //};

            //list.Add(status4);

            var status5 = new Generic.LookupItem {
                Text = "5",
                Value = "5"
            };

            list.Add(status5);

            return list;
        }


        public List<Generic.LookupItem> States() {
            var list = new List<Generic.LookupItem>();

            var states = new Dictionary<string, string> {
                { "AL", "Alabama" },
                { "AK", "Alaska" },
                { "AZ", "Arizona" },
                { "AR", "Arkansas" },
                { "CA", "California" },
                { "CO", "Colorado" },
                { "CT", "Connecticut" },
                { "DE", "Delaware" },
                { "DC", "District of Columbia" },
                { "FL", "Florida" },
                { "GA", "Georgia" },
                { "HI", "Hawaii" },
                { "ID", "Idaho" },
                { "IL", "Illinois" },
                { "IN", "Indiana" },
                { "IA", "Iowa" },
                { "KS", "Kansas" },
                { "KY", "Kentucky" },
                { "LA", "Louisiana" },
                { "ME", "Maine" },
                { "MD", "Maryland" },
                { "MA", "Massachusetts" },
                { "MI", "Michigan" },
                { "MN", "Minnesota" },
                { "MS", "Mississippi" },
                { "MO", "Missouri" },
                { "MT", "Montana" },
                { "NE", "Nebraska" },
                { "NV", "Nevada" },
                { "NH", "New Hampshire" },
                { "NJ", "New Jersey" },
                { "NM", "New Mexico" },
                { "NY", "New York" },
                { "NC", "North Carolina" },
                { "ND", "North Dakota" },
                { "OH", "Ohio" },
                { "OK", "Oklahoma" },
                { "OR", "Oregon" },
                { "PA", "Pennsylvania" },
                { "PR", "Puerto Rico" },
                { "RI", "Rhode Island" },
                { "SC", "South Carolina" },
                { "SD", "South Dakota" },
                { "TN", "Tennessee" },
                { "TX", "Texas" },
                { "UT", "Utah" },
                { "VI", "Virgin Islands" },
                { "VT", "Vermont" },
                { "VA", "Virginia" },
                { "WA", "Washington" },
                { "WV", "West Virginia" },
                { "WI", "Wisconsin" },
                { "WY", "Wyoming" }
            };

            foreach(var s in states.Keys) {
                var state = new Generic.LookupItem {
                    Text = states[s],
                    Value = s
                };

                list.Add(state);
            }


            return list;
        }


        public List<Generic.LookupItem> Provinces() {
            var list = new List<Generic.LookupItem>();

            var provinces = new Dictionary<string, string> {
                { "AB", "Alberta" },
                { "BC", "British Columbia" },
                { "MB", "Manitoba" },
                { "NB", "New Brunswick" },
                { "NL", "Newfoundland and Labrador" },
                { "NT", "Northwest Territories" },
                { "NS", "Nova Scotia" },
                { "NU", "Nunavut" },
                { "ON", "Ontario" },
                { "PE", "Prince Edward Island" },
                { "QC", "Quebec" },
                { "SK", "Saskatchewan" },
                { "YT", "Yukon" },
            };

            foreach (var s in provinces.Keys) {
                var province = new Generic.LookupItem {
                    Text = provinces[s],
                    Value = s
                };

                list.Add(province);
            }


            return list;
        }


        public List<Generic.LookupItem> FrenchProvinces()
        {
            var list = new List<Generic.LookupItem>();

            var provinces = new Dictionary<string, string> {
                { "QC", "Quebec" },
            };

            foreach (var s in provinces.Keys)
            {
                var province = new Generic.LookupItem
                {
                    Text = provinces[s],
                    Value = s
                };

                list.Add(province);
            }


            return list;
        }


        public async Task<List<Generic.LookupItem>> Dashboards() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Dashboards.Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.DashboardId.ToString()
            }).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<Generic.LookupItem>> Menus() {
            var list = new List<Generic.LookupItem>();

            using var _db = new DB.CPPContext(_options);

            list = await _db.Menus.Select(x => new Generic.LookupItem {
                Text = x.Name,
                Value = x.MenuId.ToString()
            }).AsNoTracking().ToListAsync();

            return list;
        }

        public List<Generic.LookupItem> InstallmentFrequency() {
            var list = new List<Generic.LookupItem>();

            list.Add(new Generic.LookupItem {
                Text = "NONE",
                Value = ""
            });
            list.Add(new Generic.LookupItem {
                Text = "3 Month - Special",
                Value = "10"
            });
            list.Add(new Generic.LookupItem {
                Text = "1 Year - Quarterly",
                Value = "1"
            });
            list.Add(new Generic.LookupItem {
                Text = "1 Year - Twice per year",
                Value = "2"
            });
            list.Add(new Generic.LookupItem {
                Text = "1 Year - Annual",
                Value = "9"
            });
            list.Add(new Generic.LookupItem {
                Text = "2 Year - Quarterly",
                Value = "3"
            });
            list.Add(new Generic.LookupItem {
                Text = "2 Year - Twice per year",
                Value = "4"
            });
            list.Add(new Generic.LookupItem {
                Text = "2 Year - Annual",
                Value = "5"
            });
            list.Add(new Generic.LookupItem {
                Text = "3 Year - Quarterly",
                Value = "6"
            });
            list.Add(new Generic.LookupItem {
                Text = "3 Year - Twice per year",
                Value = "7"
            });
            list.Add(new Generic.LookupItem {
                Text = "3 Year - Annual",
                Value = "8"
            });
            // check the values before adding new one
            // options are ordered by the name not the value

            return list;
        }

        public List<Generic.LookupItem> InvoiceFrequency() {
            var list = new List<Generic.LookupItem>();

            Enum.GetValues(typeof(InvoiceFrequency)).Cast<InvoiceFrequency>().ToList().ForEach(x => {
                list.Add(new Generic.LookupItem {
                    Text = x.ToString(),
                    Value = ((int)x).ToString()
                });
            });

            return list;
        }

        public List<Generic.LookupItem> TelecommuteRenewalYears()
        {
            var list = new List<Generic.LookupItem>
            {
                new()
                {
                    Text = "1",
                    Value = "1"
                },
                new()
                {
                    Text = "2",
                    Value = "2"
                },
                new()
                {
                    Text = "3",
                    Value = "3"
                },
            };

            return list;
        }
    }
}
