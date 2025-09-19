using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using CPP.Data.Business.Customers;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.MultiOrder;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.NetSuite;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteMapper
    {
        private readonly LookupsRepo _lookupsRepo;
        
        public NetSuiteMapper(LookupsRepo lookupsRepo)
        {
            _lookupsRepo = lookupsRepo;
        }

        private NetSuiteOrderExportImport Map(
            DB.Entities.MultiOrderLocation location,
            List<Generic.LookupItem> shippingMethods,
            List<Generic.LookupItem> billingTerms,
            List<Generic.LookupItem> installmentFrequencies,
            string locationPlanYearOverride = null,
            DateTime? orderShipLaterDateFallback = null)
        {
            var now = DateTime.Now;

            NetSuiteOrderExportImport export = new()
            {
                Action = string.Empty,
                LocationId = location.LocationId,
                LocationStartDate = now,
                SubscriptionStartDate = now,
                SubscriptionEndDate = now,
                TransactionDate = now,
                Name = location.Name,
                Attention = location.Attention,
                Address1 = location.Address1,
                Address2 = location.Address2,
                City = location.City,
                State = location.State,
                Zip = location.Zip,
                Phone = location.MultiOrderOrder.Phone,
                ShipMethod = shippingMethods.FirstOrDefault(m => m.Value == location.ShippingCarrier)?.Text,
                ShippingCost = location.ShippingCost,
                AddressGroup = location.AddressBillingGroup,
                InvoiceFrequency = InvoiceFrequency.Daily.ToStringCustom(),
                InstallmentFrequency = "NONE",
                ByLocation = "No",
                ByAddressGroup = "No",
                ByPurchaseOrder = "No",
                SubscriptionEndDateEntered = now,
                ManualUpload = "No",
                ShippedOrderId = location.LocationId,
                SourceSystem = SourceSystem.Multi.ToString()
            };
            if (!string.IsNullOrWhiteSpace(locationPlanYearOverride))
            {
                export.PlanYear = locationPlanYearOverride;
            }

            if (location.MultiOrderOrder != null)
            {
                export.CPPCustId = location.MultiOrderOrder.NetSuiteCustomerId;
                export.InvoiceNumber = location.MultiOrderOrder.InvoiceNumber;
                export.ShipLaterDate = location.MultiOrderOrder.DateToShipLater ?? orderShipLaterDateFallback;
                export.Phone = location.MultiOrderOrder.Phone;
                export.SpecialInstructions = location.MultiOrderOrder.SpecialInstructions;
                export.SalesRep = location.MultiOrderOrder.SalesRep;
                export.PurchaseOrder = location.MultiOrderOrder.PurchaseOrder;
                export.CustomCode = location.MultiOrderOrder.CustomCode;
                export.BillToEmail = location.MultiOrderOrder.Email;
                export.EmailCC1 = location.MultiOrderOrder.BillToEmailCC1;
                export.EmailCC2 = location.MultiOrderOrder.BillToEmailCC2;
                export.EmailCC3 = location.MultiOrderOrder.BillToEmailCC3;
                export.EmailCC4 = location.MultiOrderOrder.BillToEmailCC4;
                export.EmailCC5 = location.MultiOrderOrder.BillToEmailCC5;
                export.InvoiceFrequency = location.MultiOrderOrder.InvoiceFrequency.ToInvoiceFrequencyEnum().ToStringCustom();
                export.InstallmentFrequency = installmentFrequencies.FirstOrDefault(m => m.Value == location.MultiOrderOrder.InstallmentFrequency.ToString())?.Text ?? string.Empty;
                if (location.MultiOrderOrder.ConsolidatedByLocation)
                {
                    export.ByLocation = "Yes";
                }
                if (location.MultiOrderOrder.ConsolidatedByAddressGroup)
                {
                    export.ByAddressGroup = "Yes";
                }
                if (location.MultiOrderOrder.ConsolidatedByPurchaseOrder)
                {
                    export.ByPurchaseOrder = "Yes";
                }
                export.TermsCode = billingTerms.FirstOrDefault(m => m.Value == location.MultiOrderOrder.BillingTermId.ToString())?.Description;
                if (location.MultiOrderOrder.ManualUpload)
                {
                    export.ManualUpload = "Yes";
                }
                export.Memo = location.MultiOrderOrder.Memo;
                export.SourceSystem = location.MultiOrderOrder.CustomerType.ToCustomerTypeEnum().ToString();

                var orderType = location.MultiOrderOrder.OrderType.ToMultiOrderTypeEnum();
                switch (orderType)
                {
                    case MultiOrderType.Reship:
                        export.OrderType = NetSuiteOrderExport.OrderTypeReship;

                        break;
                }
            }

            if (location.MultiOrderLocationItems != null)
            {
                Dictionary<int, NetSuiteOrderItemExport> items = new();

                var i = 1;
                foreach (var item in location.MultiOrderLocationItems)
                {
                    items.Add(i, new NetSuiteOrderItemExport
                    {
                        Qty = item.Quantity,
                        Item = item.Item,
                        Desc = item.Description,
                        Price = item.Price.GetValueOrDefault(),
                        Order = export
                    });

                    i++;
                }

                export.Items = items;
            }

            return export;
        }

        private T Map<T>(
            INetSuiteOrder order,
            List<Generic.LookupItem> shippingMethods,
            List<Generic.LookupItem> billingTerms,
            List<Generic.LookupItem> installmentFrequencies,
            List<Generic.LookupItem> canadaProvinces,
            DateTime? locationShipLaterDateOverride = null,
            string locationPlanYearOverride = null)
            where T : NetSuiteOrderExport, new()
        {
            var export = new T {
                ShippedOrderId = order.EntityId,
                SourceSystem = SourceSystem.CPP.ToString(),
                TransactionDate = DateTime.Now
            };
            
            if (export is NetSuiteOrderExportImport exportImport && order is DB.Entities.ShippedOrder) {
                exportImport.Action = string.Empty;
            }

            // we have to keep the order of mapping
            // first customer then location
            if (order.Customer != null) {
                MapCustomer(order.Customer, shippingMethods, billingTerms, installmentFrequencies, export);
            }
            if (order.Location != null) {
                MapLocation(
                    order.Location,
                    shippingMethods,
                    export,
                    shipLaterDateOverride: locationShipLaterDateOverride,
                    planYearOverride: locationPlanYearOverride,
                    order: order);
            }

            // override customer/location values with order values
            export.InvoiceNumber = order.InvoiceNumber;
            export.Name = order.Name;
            export.Attention = order.Attention;
            export.Address1 = order.Address1;
            export.Address2 = order.Address2;
            export.City = order.City;
            export.State = order.State;
            export.Zip = order.Zip;
            if (!string.IsNullOrWhiteSpace(order.ShippingCarrier)) {
                export.ShipMethod = shippingMethods.FirstOrDefault(m => string.Equals(m.Value, order.ShippingCarrier))?.Text ?? string.Empty;
            }
            export.Phone = order.Phone;
            if (!string.IsNullOrWhiteSpace(order.CustomCode)) {
                export.CustomCode = order.CustomCode;
            }
            if (order.AddressGroup != null) {
                export.AddressGroup = order.AddressGroup.Name;
            } else if (!string.IsNullOrWhiteSpace(order.AddressBillingGroup)) { // backward compatibility
                export.AddressGroup = order.AddressBillingGroup;
            }
            if (!string.IsNullOrWhiteSpace(order.PurchaseOrder)) {
                export.PurchaseOrder = order.PurchaseOrder;
            }
            if (order.ShippingCost.HasValue) {
                export.ShippingCost = order.ShippingCost.Value;
            }

            var orderType = order.OrderType.ToShippedOrderTypeEnum();
            var pricing = order.Customer?.Pricings.FirstOrDefault();

            switch (orderType)
            {
                case ShippedOrderType.Regular:
                    if (order.Location?.DateToShip != null)
                    {
                        export.ShipLaterDate = order.Location.DateToShip;
                    }

                    break;
                case ShippedOrderType.Reship:
                    export.OrderType = NetSuiteOrderExport.OrderTypeReship;

                    break;
                case ShippedOrderType.Revision:
                    export.OrderType = NetSuiteOrderExport.OrderTypeRevision;
                    export.SubscriptionStartDate = export.TransactionDate;
                    export.SubscriptionEndDate = export.TransactionDate;
                    
                    if (order.OrderItems.Any(x => x.Item.ToUpper().EndsWith("-PREORDER")))
                    {
                        export.ShippingCost ??= pricing?.PreOrderShippingCost ?? decimal.Zero;
                    }
                    else if (canadaProvinces.Any(p => string.Equals(p.Value, order.State, StringComparison.OrdinalIgnoreCase)))
                    {
                        export.ShippingCost ??= pricing?.CanadianRevisionCost ?? decimal.Zero;
                    }
                    export.ShippingCost ??= decimal.Zero;

                    break;
                case ShippedOrderType.Renewal:
                    export.OrderType = NetSuiteOrderExport.OrderTypeRenewal;
                    export.ShippingCost ??= decimal.Zero;
                    
                    break;
                case ShippedOrderType.Replacement:
                    export.OrderType = NetSuiteOrderExport.OrderTypeReplacement;
                    export.ShippingCost ??= pricing?.ReplacementShippingCost ?? decimal.Zero;
                    
                    break;
                case ShippedOrderType.ECompliance:
                    export.OrderType = NetSuiteOrderExport.OrderTypeECompliance;
                    export.ShippingCost ??= decimal.Zero;

                    if (order.Customer is { TelecommuteRenewalDate: not null })
                    {
                        DateTime renewalDate = order.Customer.TelecommuteRenewalDate.Value;
                        int renewalYears = order.Customer.TelecommuteRenewalYears;

                        export.SubscriptionEndDate = renewalDate; // exclusive
                        export.SubscriptionStartDate = renewalDate.AddYears(-renewalYears).AddDays(1); // inclusive
                        export.LocationStartDate = export.SubscriptionStartDate;
                    }

                    break;
                case ShippedOrderType.BillOnly:
                    export.OrderType = NetSuiteOrderExport.OrderTypeRebill;

                    break;
            }

            if (order.IsInitial)
            {
                export.OrderType = NetSuiteOrderExport.OrderTypeInitial;
            }
            else if (order.IsRenewal)
            {
                export.OrderType = NetSuiteOrderExport.OrderTypeRenewal;
            }
            export.ShippingCost ??= pricing?.NewOrderShippingCost ?? decimal.Zero;

            // override initial/renewal checks
            if (orderType is ShippedOrderType.BillOnly)
            {
                export.OrderType = NetSuiteOrderExport.OrderTypeRebill;
            }

            Dictionary<int, NetSuiteOrderItemExport> items = new();
            var i = 1;
            foreach (var item in order.OrderItems) {
                var exportItem = new NetSuiteOrderItemExport {
                    Order = export
                };
                items.Add(i, MapItem(item, exportItem));

                i++;
            }
            export.Items = items;

            return export;
        }

        private NetSuiteOrderItemExport MapItem(
            INetSuiteOrderItem item,
            NetSuiteOrderItemExport export = null)
        {
            export ??= new NetSuiteOrderItemExport();

            var order = item.Order;
            var orderType = order?.OrderType.ToShippedOrderTypeEnum();

            // used for price calculation
            var pricing = order?.Customer?.Pricings?.FirstOrDefault();

            var startDate = order?.Location?.StartDate;
            // overwrite start date for quantity update orders
            // as their date should be current date
            if (orderType == ShippedOrderType.QuantityUpdate) {
                startDate = DateTime.Today;
            }
            
            var endDate = order?.Customer?.SubscriptionEndDate ?? order?.Location?.EndDate;
            var daysRemaining = (endDate - startDate) ?? TimeSpan.Zero;

            var sku = item.Item;

            export.Qty = item.Qty;
            export.Desc = item.Description;
            export.Price = 0;

            bool proratePrices = orderType is
                ShippedOrderType.Regular or ShippedOrderType.QuantityUpdate or ShippedOrderType.BillOnly;
            bool setPrices =
                proratePrices ||
                orderType is ShippedOrderType.Renewal or ShippedOrderType.ECompliance;

            // price calculation
            if (setPrices)
            {
                var calculatedPrice = PricingHelper.GetPrice(sku, order.Customer, out bool isCpp, out int cppYears);
                export.Price = item.Price ?? calculatedPrice;

                // we start calculation if the remaining days is one month less than total amount of years
                // month is 30 days
                if (proratePrices &&
                    item.Order!.Customer.IsProRated &&
                    export.Price > 0 &&
                    isCpp &&
                    daysRemaining >= TimeSpan.FromDays(30) &&
                    daysRemaining <= TimeSpan.FromDays((cppYears * 12 - 1) * 30))
                {
                    // calculation value for each quarter
                    var qtrFactor = PricingHelper.CalculateQuarterlyFactor(export.Price, cppYears);
                    // calculation of how many quarters we need to discount
                    var discountTimes = PricingHelper.CalculateDiscountTimes(daysRemaining.Days, cppYears);

                    export.Price = PricingHelper.CalculateProratedPrice(export.Price, qtrFactor, discountTimes);
                }
            }
            else
            {
                export.Price = orderType switch
                {
                    ShippedOrderType.Replacement => item.Price ?? decimal.Zero,
                    ShippedOrderType.Revision when sku.ToUpper().EndsWith("-PREORDER") => pricing?.Preorder ?? decimal.Zero,
                    _ => export.Price
                };
            }

            if (order != null &&
                orderType is ShippedOrderType.Revision or ShippedOrderType.Reship or ShippedOrderType.Replacement)
            {
                Regex cppRegex = new(@"^[123]CPP\w*");
                if (cppRegex.IsMatch(sku))
                {
                    sku = sku.Substring(4);
                }
            }

            export.Item = sku;

            return export;
        }
        
        private T MapCustomer<T>(
            DB.Entities.Customer customer,
            List<Generic.LookupItem> shippingMethods,
            List<Generic.LookupItem> billingTerms,
            List<Generic.LookupItem> installmentFrequencies,
            T export = null)
            where T : NetSuiteOrderExport, new()
        {
            export ??= new T();

            export.CPPCustId = customer.CustomerId.ToString();
            export.ShipMethod = shippingMethods.FirstOrDefault(m => string.Equals(m.Value, customer.DefaultShippingCarrier))?.Text ?? string.Empty;
            export.SalesRep = customer.SalesRep;
            export.PurchaseOrder = customer.BlanketPurchaseOrder;
            export.CustomCode = customer.CustomCode;
            export.BillToEmail = customer.BillToEmail;
            export.EmailCC1 = customer.BillToEmailCC1;
            export.EmailCC2 = customer.BillToEmailCC2;
            export.EmailCC3 = customer.BillToEmailCC3;
            export.EmailCC4 = customer.BillToEmailCC4;
            export.EmailCC5 = customer.BillToEmailCC5;
            export.InvoiceFrequency = ((InvoiceFrequency?)customer.InvoiceFrequency).ToString() ?? string.Empty;
            export.InstallmentFrequency = installmentFrequencies.FirstOrDefault(m => m.Value == customer.InstallmentFrequency.ToString())?.Text ?? string.Empty;
            export.ByLocation = customer.ConsolidatedByLocation ? "Yes" : "No";
            export.ByAddressGroup = customer.ConsolidatedByAddressGroup ? "Yes" : "No";
            export.ByPurchaseOrder = customer.ConsolidatedByPurchaseOrder ? "Yes" : "No";
            export.TermsCode = billingTerms.FirstOrDefault(m => m.Value == customer.BillingTermId.ToString())?.Description ?? string.Empty;
            export.SubscriptionEndDateEntered = customer.SubscriptionEndDate;
            export.ManualUpload = customer.ManualUpload ? "Yes" : "No";
            export.Memo = customer.Memo;
            export.SourceSystem = customer.CustomerType.ToCustomerTypeEnum().ToString();

            return export;
        }
 
        private T MapLocation<T>(
            DB.Entities.Location location,
            List<Generic.LookupItem> shippingMethods,
            T export = null,
            bool mapAddress = false,
            DateTime? shipLaterDateOverride = null,
            string planYearOverride = null,
            INetSuiteOrder order = null)
            where T : NetSuiteOrderExport, new()
        {
            export ??= new T();

            export.LocationId = location.LocationId;
            export.Status = location.Status;
            export.LocationStartDate = location.OriginalSubscriptionDate;
            export.SubscriptionStartDate = location.StartDate;
            export.SubscriptionEndDate = location.EndDate;
            export.InvoiceNumber = location.InvoiceNumber;
            export.ShipLaterDate = location.DateToShip;
            if (shipLaterDateOverride.HasValue)
            {
                export.ShipLaterDate = shipLaterDateOverride == DateTime.MinValue
                    ? null
                    : shipLaterDateOverride;
            }
            export.PlanYear = location.PlanYear?.ToString();
            if (!string.IsNullOrWhiteSpace(planYearOverride))
            {
                export.PlanYear = planYearOverride;
            }
            
            if (mapAddress) {
                export.Name = location.Name;
                export.Attention = location.Attention;
                export.Address1 = location.Address1;
                export.Address2 = location.Address2;
                export.City = location.City;
                export.State = location.State;
                export.Zip = location.Zip;
                export.Phone = location.Phone;
            }

            var shipMethod = shippingMethods.FirstOrDefault(m => m.Value == location.ShippingCarrier)?.Text;
            if (!string.IsNullOrWhiteSpace(shipMethod))
            {
                export.ShipMethod = shipMethod;
            }
            export.SpecialInstructions = location.SpecialInstructions;
            DB.Entities.AddressGroup addressGroup = location.AddressGroup ?? order?.AddressGroup;
            if (addressGroup != null)
            {
                export.AddressGroup = addressGroup.Name;
            }
            if (!string.IsNullOrWhiteSpace(location.PurchaseOrder))
            {
                export.PurchaseOrder = location.PurchaseOrder;
            }
            if (!string.IsNullOrWhiteSpace(location.CustomCode))
            {
                export.CustomCode = location.CustomCode;
            }
            export.InactiveDate = location.InactiveDate;

            DB.Entities.Customer customer = location.Customer ?? order?.Customer;
            if (customer != null)
            {
                if (customer.ConsolidatedByAddressGroup && !string.IsNullOrWhiteSpace(addressGroup?.BillToEmail))
                {
                    export.BillToEmail = addressGroup.BillToEmail;
                    export.EmailCC1 = addressGroup.BillToEmailCC1;
                    export.EmailCC2 = addressGroup.BillToEmailCC2;
                    export.EmailCC3 = addressGroup.BillToEmailCC3;
                    export.EmailCC4 = addressGroup.BillToEmailCC4;
                    export.EmailCC5 = addressGroup.BillToEmailCC5;
                }

                if (customer.ConsolidatedByLocation && !string.IsNullOrWhiteSpace(location.BillToEmail))
                {
                    export.BillToEmail = location.BillToEmail;
                    export.EmailCC1 = location.BillToEmailCC1;
                    export.EmailCC2 = location.BillToEmailCC2;
                    export.EmailCC3 = location.BillToEmailCC3;
                    export.EmailCC4 = location.BillToEmailCC4;
                    export.EmailCC5 = location.BillToEmailCC5;
                }
            }

            return export;
        }

        public async Task<IList<T>> Map<T>(IList<DB.Entities.Location> locations) where T : NetSuiteOrderExport, new()
        {
            var shippingMethods = _lookupsRepo.ShippingMethods();
            var billingTerms = await _lookupsRepo.BillingTerms();
            var installmentFrequencies = _lookupsRepo.InstallmentFrequency();

            return locations
                .Select(location =>
                {
                    var export = new T();

                    // we have to keep the order of mapping
                    // first customer then location
                    if (location.Customer != null)
                    {
                        MapCustomer(location.Customer, shippingMethods, billingTerms, installmentFrequencies, export);
                    }
                    MapLocation(location, shippingMethods, export, true, DateTime.MinValue);

                    Dictionary<int, NetSuiteOrderItemExport> items = new();
                    var i = 1;
                    foreach (var item in location.LocationItems)
                    {
                        var exportItem = new NetSuiteOrderItemExport
                        {
                            Order = export
                        };
                        items.Add(i, MapItem(item, exportItem));

                        i++;
                    }

                    export.Items = items;

                    return export;
                })
                .ToList();
        }

        // Split methods by purpose to avoid possible complexity
        // There is a case where the data is different for the NetSuite and internal exports
        public async Task<IList<T>> MapNetSuite<T>(IList<INetSuiteOrder> orders) where T : NetSuiteOrderExport, new() =>
            await MapInternal<T>(orders, DateTime.Now, SourceSystem.CPP.ToString());

        public async Task<IList<T>> Map<T>(IList<INetSuiteOrder> orders) where T : NetSuiteOrderExport, new() =>
            await MapInternal<T>(orders, DateTime.MinValue);

        public async Task<IList<NetSuiteOrderExportImport>> MapNetSuite(IList<DB.Entities.MultiOrderLocation> orders) =>
            await MapInternal(orders, SourceSystem.Multi.ToString(), DateTime.Now);

        public async Task<IList<NetSuiteOrderExportImport>> Map(IList<DB.Entities.MultiOrderLocation> orders) =>
            await MapInternal(orders);

        private async Task<IList<T>> MapInternal<T>(
            IList<INetSuiteOrder> orders,
            DateTime? locationShipLaterDateOverride = null,
            string locationPlanYearOverride = null)
            where T : NetSuiteOrderExport, new()
        {
            var shippingMethods = _lookupsRepo.ShippingMethods();
            var billingTerms = await _lookupsRepo.BillingTerms();
            var installmentFrequencies = _lookupsRepo.InstallmentFrequency();
            var canadaProvinces = _lookupsRepo.Provinces();

            return orders
                .Select(order => Map<T>(
                    order,
                    shippingMethods,
                    billingTerms,
                    installmentFrequencies,
                    canadaProvinces,
                    locationShipLaterDateOverride,
                    locationPlanYearOverride))
                .ToList();
        }

        private async Task<IList<NetSuiteOrderExportImport>> MapInternal(
            IList<DB.Entities.MultiOrderLocation> orders,
            string locationPlanYearOverride = null,
            DateTime? orderShipLaterDateFallback = null)
        {
            var shippingMethods = _lookupsRepo.ShippingMethods();
            var billingTerms = await _lookupsRepo.BillingTerms();
            var installmentFrequencies = _lookupsRepo.InstallmentFrequency();

            return orders
                .Select(order => Map(
                    order,
                    shippingMethods,
                    billingTerms,
                    installmentFrequencies,
                    locationPlanYearOverride,
                    orderShipLaterDateFallback))
                .ToList();
        }
    }
}