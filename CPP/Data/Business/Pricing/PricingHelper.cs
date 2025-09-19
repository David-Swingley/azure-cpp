using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using CPP.Data.Business.Cache;
using CPP.Data.Business.Customers;

namespace CPP.Data.Business.Pricing
{
    public static class PricingHelper
    {
        private static readonly decimal FloorValue = 16.95m;
        private static readonly int QuartersInYear = 4;
        private static readonly int MonthsInQuarter = 3;
        private static readonly int DaysInMonth = 30;
        
        private static readonly Regex CPP501Y = new(@"1CPP\w\w50(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP502Y = new(@"2CPP\w\w50(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP503Y = new(@"3CPP\w\w50(SP)?", RegexOptions.Compiled);

        private static readonly Regex CPP601Y = new(@"1CPP\w\w60(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP602Y = new(@"2CPP\w\w60(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP603Y = new(@"3CPP\w\w60(SP)?", RegexOptions.Compiled);

        private static readonly Regex CPP801Y = new(@"1CPP\w\w80(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP802Y = new(@"2CPP\w\w80(SP)?", RegexOptions.Compiled);
        private static readonly Regex CPP803Y = new(@"3CPP\w\w80(SP)?", RegexOptions.Compiled);

        private static readonly Regex Fed1Y = new("1CPPFED3400(SP)?", RegexOptions.Compiled);
        private static readonly Regex Fed2Y = new("2CPPFED3400(SP)?", RegexOptions.Compiled);
        private static readonly Regex Fed3Y = new("3CPPFED3400(SP)?", RegexOptions.Compiled);

        private static readonly Regex EComplianceSingle = new(@"eCompliance-\w\w(50|80)(SP)?", RegexOptions.Compiled);
        private static readonly Regex EComplianceAllUS = new("TCPKG1(SP)?$", RegexOptions.Compiled);
        private static readonly Regex EComplianceAllCA = new("TCPKG1CAN(FR)?$", RegexOptions.Compiled);

        private static readonly Regex CPP50Regex = new(@"[1-3]CPP\w\w50(SP)?", RegexOptions.Compiled);

        public static readonly Regex CppRegex = new(@"^([123])CPP(?:[a-zA-Z][a-zA-Z])?(FED|50|60|80)\w*", RegexOptions.Compiled);

        public static bool IsCPP501YCode(this string input)
        {
            return CPP501Y.IsMatch(input);
        }

        public static bool IsCPP502YCode(this string input)
        {
            return CPP502Y.IsMatch(input);
        }

        public static bool IsCPP503YCode(this string input)
        {
            return CPP503Y.IsMatch(input);
        }

        public static bool IsCPP601YCode(this string input)
        {
            return CPP601Y.IsMatch(input);
        }

        public static bool IsCPP602YCode(this string input)
        {
            return CPP602Y.IsMatch(input);
        }

        public static bool IsCPP603YCode(this string input)
        {
            return CPP603Y.IsMatch(input);
        }

        public static bool IsCPP801YCode(this string input)
        {
            return CPP801Y.IsMatch(input);
        }

        public static bool IsCPP802YCode(this string input)
        {
            return CPP802Y.IsMatch(input);
        }

        public static bool IsCPP803YCode(this string input)
        {
            return CPP803Y.IsMatch(input);
        }

        public static bool IsFed1YCode(this string input)
        {
            return Fed1Y.IsMatch(input);
        }

        public static bool IsFed2YCode(this string input)
        {
            return Fed2Y.IsMatch(input);
        }

        public static bool IsFed3YCode(this string input)
        {
            return Fed3Y.IsMatch(input);
        }

        public static bool IsEComplianceSingle(this string input)
        {
            return EComplianceSingle.IsMatch(input);
        }

        public static bool IsEComplianceAllUS(this string input)
        {
            return EComplianceAllUS.IsMatch(input);
        }

        public static bool IsEComplianceAllCA(this string input)
        {
            return EComplianceAllCA.IsMatch(input);
        }

        public static void SetPrice(this DB.Entities.Pricing pricing, string item, decimal? price, out bool addCustomItem)
        {
            addCustomItem = false;

            if (pricing == null || string.IsNullOrWhiteSpace(item) || price is not > decimal.Zero)
            {
                return;
            }

            if (item.IsFed1YCode())
            {
                pricing.Fed1yr = price.Value;

                return;
            }

            if (item.IsFed2YCode())
            {
                pricing.Fed2yr = price.Value;

                return;
            }

            if (item.IsFed3YCode())
            {
                pricing.Fed3yr = price.Value;

                return;
            }

            if (item.IsCPP501YCode())
            {
                pricing.Cpp501yr = price.Value;

                return;
            }

            if (item.IsCPP502YCode())
            {
                pricing.Cpp502yr = price.Value;

                return;
            }

            if (item.IsCPP503YCode())
            {
                pricing.Cpp503yr = price.Value;

                return;
            }

            if (item.IsCPP601YCode())
            {
                pricing.Cpp601yr = price.Value;

                return;
            }

            if (item.IsCPP602YCode())
            {
                pricing.Cpp602yr = price.Value;

                return;
            }

            if (item.IsCPP603YCode())
            {
                pricing.Cpp603yr = price.Value;

                return;
            }

            if (item.IsCPP801YCode())
            {
                pricing.Cpp801yr = price.Value;

                return;
            }

            if (item.IsCPP802YCode())
            {
                pricing.Cpp802yr = price.Value;

                return;
            }

            if (item.IsCPP803YCode())
            {
                pricing.Cpp803yr = price.Value;

                return;
            }

            if (item.IsEComplianceSingle())
            {
                pricing.EComplianceSingle = price.Value;

                return;
            }

            if (item.IsEComplianceAllUS())
            {
                pricing.EComplianceAllUS = price.Value;

                return;
            }

            if (item.IsEComplianceAllCA())
            {
                pricing.EComplianceAllCA = price.Value;

                return;
            }

            addCustomItem = true;
        }

        public static decimal? GetPrice(string sku, DB.Entities.Customer customer) =>
            GetPrice(sku, customer, out _, out _);

        public static decimal GetPrice(
            string sku,
            DB.Entities.Customer customer,
            out bool isCpp,
            out int cppYears)
        {
            var cppMatch = CppRegex.Match(sku);
            isCpp = cppMatch.Success;
            cppYears = isCpp
                ? int.Parse(cppMatch.Groups[1].Value)
                : 0;

            if (customer != null)
            {
                DB.Entities.Pricing pricing = customer.Pricings?.FirstOrDefault();
                if (pricing != null)
                {
                    if (isCpp)
                    {
                        return (years: cppYears, cppMatch.Groups[2].Value) switch
                        {
                            (1, "50") => pricing.Cpp501yr,
                            (1, "60") => pricing.Cpp601yr,
                            (1, "80") => pricing.Cpp801yr,
                            (2, "50") => pricing.Cpp502yr,
                            (2, "60") => pricing.Cpp602yr,
                            (2, "80") => pricing.Cpp802yr,
                            (3, "50") => pricing.Cpp503yr,
                            (3, "60") => pricing.Cpp603yr,
                            (3, "80") => pricing.Cpp803yr,
                            (1, "FED") => pricing.Fed1yr,
                            (2, "FED") => pricing.Fed2yr,
                            (3, "FED") => pricing.Fed3yr,
                            _ => decimal.Zero
                        };
                    }

                    if (sku.StartsWith("eCompliance-"))
                    {
                        return pricing.EComplianceSingle;
                    }

                    if (sku.StartsWith("TCPKG1"))
                    {
                        return sku switch
                        {
                            "TCPKG1" => pricing.EComplianceAllUS,
                            "TCPKG1SP" => pricing.EComplianceAllUS,
                            "TCPKG1CAN" => pricing.EComplianceAllCA,
                            _ => decimal.Zero
                        };
                    }
                }

                DB.Entities.PricingItem pricingItem = customer.PricingItems is { Count: > 0 }
                    ? customer.PricingItems.FirstOrDefault(pi => pi.Name == sku)
                    : CacheHelper.GetPricingItems().FirstOrDefault(pi => pi.CustomerId == customer.CustomerId && pi.Name == sku);
                if (pricingItem != null)
                {
                    return pricingItem.Price;
                }
            }

            return CacheHelper.GetItems().FirstOrDefault(i => i.Name == sku)?.DefaultPrice ?? decimal.Zero;
        }

        public static decimal GetPrice(
            DB.Entities.ReplacementOrderItem item,
            DB.Entities.Customer customer)
        {
            decimal? price = null;
            if (item.Price != null)
            {
                price = item.Price;
            }
            else
            {
                // load price first from customer overrides
                DB.Entities.PricingItem pricingItem = customer.PricingItems is { Count: > 0 }
                    ? customer.PricingItems.FirstOrDefault(pi => pi.Name == item.Item)
                    : CacheHelper.GetPricingItems().FirstOrDefault(pi => pi.CustomerId == customer.CustomerId && pi.Name == item.Item);
                if (pricingItem != null)
                {
                    price = pricingItem.Price;
                }

                // if not found try master items default price
                price ??= CacheHelper.GetItems().FirstOrDefault(x => x.Name == item.Item)?.DefaultPrice;

                // if replace 50 price is configured and bigger and product matches CPP50
                // overwrite the price
                var cppMatch = CPP50Regex.Match(item.Item);
                if (cppMatch.Success)
                {
                    DB.Entities.Pricing pricing = customer.Pricings.FirstOrDefault();
                    if (pricing is { Replacement50: > 0 })
                    {
                        price = pricing.Replacement50;
                    }
                }
            }

            return price ?? decimal.Zero;
        }

        public static Dictionary<string, List<PricingProratedTier>> GetProratedPrices(Customer customer, Pricing pricing)
        {
            Dictionary<string, List<PricingProratedTier>> map = new();

            if (customer is not { IsProRated: true, DefaultPlanYear: not null, SubscriptionEndDate: not null } ||
                pricing == null)
            {
                return map;
            }

            DateTime endDate = customer.SubscriptionEndDate.Value;
            int planYears = customer.DefaultPlanYear.Value;

            switch (customer.DefaultPlanYear)
            {
                case 1:
                    if (pricing.Fed1yr > 0)
                    {
                        map.Add(nameof(pricing.Fed1yr), CalculateProratedPrices(pricing.Fed1yr, endDate, planYears));
                    }
                    if (pricing.Cpp501yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp501yr), CalculateProratedPrices(pricing.Cpp501yr, endDate, planYears));
                    }
                    if (pricing.Cpp601yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp601yr), CalculateProratedPrices(pricing.Cpp601yr, endDate, planYears));
                    }
                    if (pricing.Cpp801yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp801yr), CalculateProratedPrices(pricing.Cpp801yr, endDate, planYears));
                    }

                    break;
                case 2:
                    if (pricing.Fed2yr > 0)
                    {
                        map.Add(nameof(pricing.Fed2yr), CalculateProratedPrices(pricing.Fed2yr, endDate, planYears));
                    }
                    if (pricing.Cpp502yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp502yr), CalculateProratedPrices(pricing.Cpp502yr, endDate, planYears));
                    }
                    if (pricing.Cpp602yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp602yr), CalculateProratedPrices(pricing.Cpp602yr, endDate, planYears));
                    }
                    if (pricing.Cpp802yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp802yr), CalculateProratedPrices(pricing.Cpp802yr, endDate, planYears));
                    }

                    break;
                case 3:
                    if (pricing.Fed3yr > 0)
                    {
                        map.Add(nameof(pricing.Fed3yr), CalculateProratedPrices(pricing.Fed3yr, endDate, planYears));
                    }
                    if (pricing.Cpp503yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp503yr), CalculateProratedPrices(pricing.Cpp503yr, endDate, planYears));
                    }
                    if (pricing.Cpp603yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp603yr), CalculateProratedPrices(pricing.Cpp603yr, endDate, planYears));
                    }
                    if (pricing.Cpp803yr > 0)
                    {
                        map.Add(nameof(pricing.Cpp803yr), CalculateProratedPrices(pricing.Cpp803yr, endDate, planYears));
                    }

                    break;
            }

            return map;
        }

        public static List<PricingProratedTier> CalculateProratedPrices(
            decimal currentPrice,
            DateTime coterminousDate,
            int planYears)
        {
            List<PricingProratedTier> tiers = new();

            DateTime startDate = coterminousDate.AddYears(-planYears);
            int numberOfQuarters = planYears * QuartersInYear;
            decimal quarterlyFactor = CalculateQuarterlyFactor(currentPrice, planYears);

            for (int i = 0; i < numberOfQuarters; i++)
            {
                int index = i + 1;

                PricingProratedTier tier = new()
                {
                    Quarter = $"Q{index}",
                    StartDate = startDate.AddMonths(i * MonthsInQuarter), // inclusive
                    EndDate = startDate.AddMonths((i + 1) * MonthsInQuarter).AddDays(-1), // inclusive
                    Price = CalculateProratedPrice(currentPrice, quarterlyFactor, i),
                };

                tiers.Add(tier);
            }

            return tiers;
        }

        public static decimal CalculateQuarterlyFactor(decimal currentPrice, int planYears)
        {
            decimal monthlyFactor = currentPrice - FloorValue;
            int numberOfQuarters = planYears * QuartersInYear;

            return Math.Ceiling(monthlyFactor / numberOfQuarters * 100) / 100;
        }

        public static int CalculateDiscountTimes(int numberOfDays, int planYears)
        {
            decimal numberOfMonthsRemaining = Math.Ceiling(Convert.ToDecimal(numberOfDays) / DaysInMonth);
            int numberOfQuartersRemaining = Convert.ToInt32(Math.Ceiling(numberOfMonthsRemaining / MonthsInQuarter));
            int numberOfQuarters = planYears * QuartersInYear;

            return numberOfQuarters - numberOfQuartersRemaining;
        }

        public static decimal CalculateProratedPrice(decimal currentPrice, decimal quarterlyFactor, int discountTimes)
        {
            return Math.Ceiling((currentPrice - (quarterlyFactor * discountTimes)) * 100) / 100;
        }
    }
}
