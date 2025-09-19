using System;
using System.Collections.Generic;
using System.Linq;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Uploads;

namespace CPP.Data.Business.Customers
{
    public static class CustomerMapper
    {
        public static CustomerSearchResponse MapSearchResponse(DB.Entities.Customer c)
        {
            CustomerSearchResponse response = new()
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Active = c.Active,
                Memo = c.Memo,
                SalesRep = c.SalesRep,
                SystemOrigin = c.SystemOrigin.ToSystemOriginEnum().ToString(),
            };

            if (c.CustomerLogins != null)
            {
                response.LoginCount = c.CustomerLogins.Count;
            }

            if (c.Locations != null)
            {
                response.LocationCount = c.Locations.Count(l =>
                    l.LocationType == LocationType.Physical.ToInt() && l.Status == LocationStatus.Active.ToByte());
            }

            return response;
        }

        public static Customer Map(DB.Entities.Customer c)
        {
            Customer customer = new()
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Memo = c.Memo,
                Active = c.Active,
                EmailRenewals = c.EmailRenewals,
                EmailTracking = c.EmailTracking,
                IsProRated = c.IsProRated,
                ManualUpload = c.ManualUpload,
                DefaultShippingCarrier = c.DefaultShippingCarrier,
                IntranetKey = c.IntranetKey,
                CustomCode = c.CustomCode,
                RequireReplacementApproval = c.RequireReplacementApproval.GetValueOrDefault(),
                UseAutoAddons = c.UseAutoAddons.GetValueOrDefault(),
                IsDistributor = c.IsDistributor.GetValueOrDefault(),
                DefaultPlanYear = c.DefaultPlanYear,
                Notes = c.Notes,
                TelecommuteStates = c.TelecommuteStates,
                TelecommuteStatesSpanish = c.TelecommuteStatesSpanish,
                TelecommuteProvinces = c.TelecommuteProvinces,
                TelecommuteProvincesFrench = c.TelecommuteProvincesFrench,
                TelecommuteRenewalDate = c.TelecommuteRenewalDate,
                TelecommuteRenewalYears = c.TelecommuteRenewalYears,
                EmployeePDFEmail = c.EmployeePDFEmail,
                SalesRep = c.SalesRep,
                SubscriptionEndDate = c.SubscriptionEndDate,
                BillingTermId = c.BillingTermId,
                InstallmentFrequency = c.InstallmentFrequency,
                BillToEmail = c.BillToEmail,
                BillToEmailCC1 = c.BillToEmailCC1,
                BillToEmailCC2 = c.BillToEmailCC2,
                BillToEmailCC3 = c.BillToEmailCC3,
                BillToEmailCC4 = c.BillToEmailCC4,
                BillToEmailCC5 = c.BillToEmailCC5,
                InvoiceFrequency = c.InvoiceFrequency,
                ConsolidatedByLocation = c.ConsolidatedByLocation,
                ConsolidatedByAddressGroup = c.ConsolidatedByAddressGroup,
                ConsolidatedByPurchaseOrder = c.ConsolidatedByPurchaseOrder,
                CustomerType = c.CustomerType,
                OutsolveId = c.OutsolveId,
                BlanketPurchaseOrder = c.BlanketPurchaseOrder,
                SystemOrigin = c.SystemOrigin,
            };

            if (c.AddressGroups != null)
            {
                customer.AddressGroups = c.AddressGroups.OrderBy(ag => ag.Name).Select(ag => AddressGroupMapper.Map(ag)).ToList();
            }

            if (c.CustomerLogins != null)
            {
                customer.LoginCount = c.CustomerLogins.Count;
            }

            if (c.Locations != null)
            {
                customer.LocationCount = c.Locations.Count(l =>
                    l.LocationType == LocationType.Physical.ToInt() && l.Status == LocationStatus.Active.ToByte());

                DB.Entities.Location eComplianceLocation =
                    c.Locations.FirstOrDefault(l => l.LocationType == LocationType.eCompliance.ToInt());
                if (eComplianceLocation != null)
                {
                    customer.EComplianceLocationName = eComplianceLocation.Name;
                    customer.EComplianceLocationAttention = eComplianceLocation.Attention;
                    customer.EComplianceLocationAddress1 = eComplianceLocation.Address1;
                    customer.EComplianceLocationAddress2 = eComplianceLocation.Address2;
                    customer.EComplianceLocationCity = eComplianceLocation.City;
                    customer.EComplianceLocationState = eComplianceLocation.State;
                    customer.EComplianceLocationZip = eComplianceLocation.Zip;
                    customer.EComplianceLocationPhone = eComplianceLocation.Phone;
                    customer.EComplianceLocationAddressGroupId = eComplianceLocation.AddressGroupId;
                    customer.EComplianceLocationPurchaseOrder = eComplianceLocation.PurchaseOrder;
                }
            }

            return customer;
        }

        public static DB.Entities.Customer Map(Customer c)
        {
            return new DB.Entities.Customer
            {
                Name = c.Name,
                Active = c.Active,
                Memo = c.Memo,
                EmailRenewals = c.EmailRenewals,
                EmailTracking = c.EmailTracking,
                IsProRated = c.IsProRated,
                DefaultShippingCarrier = c.DefaultShippingCarrier,
                RequireReplacementApproval = c.RequireReplacementApproval,
                UseAutoAddons = c.UseAutoAddons,
                IsDistributor = c.IsDistributor,
                IntranetKey = c.IntranetKey,
                CustomCode = c.CustomCode,
                DefaultPlanYear = c.DefaultPlanYear,
                Notes = c.Notes,
                SalesRep = c.SalesRep,
                BillToEmail = c.BillToEmail,
                BillToEmailCC1 = c.BillToEmailCC1,
                BillToEmailCC2 = c.BillToEmailCC2,
                BillToEmailCC3 = c.BillToEmailCC3,
                BillToEmailCC4 = c.BillToEmailCC4,
                BillToEmailCC5 = c.BillToEmailCC5,
                InvoiceFrequency = c.InvoiceFrequency,
                ConsolidatedByLocation = c.ConsolidatedByLocation,
                ConsolidatedByAddressGroup = c.ConsolidatedByAddressGroup,
                ConsolidatedByPurchaseOrder = c.ConsolidatedByPurchaseOrder,
                ManualUpload = c.ManualUpload,
                CustomerType = c.CustomerType.GetValueOrDefault(),
                OutsolveId = c.OutsolveId,
                BlanketPurchaseOrder = c.BlanketPurchaseOrder,
                SystemOrigin = c.SystemOrigin,
                SubscriptionEndDate = c.SubscriptionEndDate,
                BillingTermId = c.BillingTermId,
                InstallmentFrequency = c.InstallmentFrequency,
            };
        }

        public static DB.Entities.Customer Map(
            CustomerUpload c,
            List<Generic.LookupItem> shippingMethods,
            List<Generic.LookupItem> billingTerms,
            List<Generic.LookupItem> installmentFrequencies)
        {
            Enum.TryParse(c.CustomerType, out CustomerType customerType);
            int.TryParse(billingTerms.FirstOrDefault(x => x.Text == c.BillingTerms)?.Value, out var billingTermId);
            
            var installmentFrequencyValue =
                installmentFrequencies.FirstOrDefault(x => x.Text == c.InstallmentFrequency)?.Value;
            int? installmentFrequency =
                !string.IsNullOrEmpty(installmentFrequencyValue) && int.TryParse(installmentFrequencyValue, out var iF) ? iF : null;

            return new DB.Entities.Customer
            {
                Name = c.Name,
                CustomerType = customerType.ToInt(),
                Memo = c.Memo,
                CustomCode = c.CustomCode,
                DefaultPlanYear = c.DefaultPlanYear,
                Notes = c.Notes,
                SalesRep = c.SalesRep,
                SubscriptionEndDate = c.SubscriptionEndDateEntered,
                BillToEmail = c.BillToEmail,
                BillToEmailCC1 = c.EmailCC1,
                BillToEmailCC2 = c.EmailCC2,
                BillToEmailCC3 = c.EmailCC3,
                BillToEmailCC4 = c.EmailCC4,
                BillToEmailCC5 = c.EmailCC5,
                ConsolidatedByLocation = c.ByLocation == "Yes",
                ConsolidatedByAddressGroup = c.ByAddressGroup == "Yes",
                ConsolidatedByPurchaseOrder = c.ByPurchaseOrder == "Yes",
                ManualUpload = c.ManualUpload == "Yes",
                BlanketPurchaseOrder = c.BlanketPO,
                OutsolveId = c.OutsolveId,
                
                DefaultShippingCarrier = shippingMethods.FirstOrDefault(x => x.Text == c.DefaultShippingMethod)?.Value ?? string.Empty,
                BillingTermId = billingTermId,
                InstallmentFrequency = installmentFrequency,
                InvoiceFrequency = c.InvoiceFrequency.ToInvoiceFrequencyEnum().ToByte(),
                
                EmailRenewals = true,
                EmailShipments = true,
                RequireReplacementApproval = false,
                EmailTracking = true,
                IsProRated = true,
                UseAutoAddons = true,
                IsDistributor = false,
                
                Active = true,
                IntranetKey = string.Empty,
            };
        }
    }
}