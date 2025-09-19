using System.Linq;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Items;

namespace CPP.Data.Business.Locations
{
    public static class LocationMapper
    {
        public static Location Map(DB.Entities.Location l)
        {
            Location location = new()
            {
                LocationId = l.LocationId,
                CustomerId = l.CustomerId,
                HasInitialAddress = l.HasInitialAddress.GetValueOrDefault(),
                Name = l.Name,
                Attention = l.Attention,
                Address1 = l.Address1,
                Address2 = l.Address2,
                City = l.City,
                State = l.State,
                Zip = l.Zip,
                Phone = l.Phone,
                Status = l.Status,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                InvoiceNumber = l.InvoiceNumber,
                ShippingCarrier = l.ShippingCarrier,
                PlanYear = l.PlanYear,
                SpecialInstructions = l.SpecialInstructions,
                IsBadAddress = l.IsBadAddress,
                IsOnHold = l.IsOnHold.GetValueOrDefault(false),
                IsRenewalRequested = l.IsRenewalRequested,
                DateToShip = l.DateToShip,
                OriginalSubscriptionDate = l.OriginalSubscriptionDate,
                InactiveDate = l.InactiveDate,
                PurchaseOrder = l.PurchaseOrder,
                CustomCode = l.CustomCode,
                ShippingCost = l.ShippingCost,
                ShippingCarrierFulfillment = l.ShippingCarrierFulfillment,
                ShippingCostFulfillment = l.ShippingCostFulfillment,
                AddressGroupId = l.AddressGroupId,
                QRCodeEmail = l.QRCodeEmail,
                BillToEmail = l.BillToEmail,
                BillToEmailCC1 = l.BillToEmailCC1,
                BillToEmailCC2 = l.BillToEmailCC2,
                BillToEmailCC3 = l.BillToEmailCC3,
                BillToEmailCC4 = l.BillToEmailCC4,
                BillToEmailCC5 = l.BillToEmailCC5,
            };

            if (l.LocationItems != null)
            {
                location.Items = l.LocationItems
                    .Select(i => FulfillmentItemMapper.Map(i, l.Customer))
                    .ToList();
            }

            if (l.Customer != null)
            {
                if (string.IsNullOrWhiteSpace(l.ShippingCarrier))
                {
                    location.ShippingCarrier = l.Customer.DefaultShippingCarrier;
                }

                if (string.IsNullOrWhiteSpace(location.CustomCode))
                {
                    location.CustomCode = l.Customer.CustomCode;
                }

                if (string.IsNullOrWhiteSpace(location.PurchaseOrder))
                {
                    location.PurchaseOrder = l.Customer.BlanketPurchaseOrder;
                }

                if (!l.ShippingCost.HasValue && l.Customer.Pricings is { Count: > 0 })
                {
                    DB.Entities.Pricing pricing = l.Customer.Pricings.First();

                    location.ShippingCost = pricing.NewOrderShippingCost;
                }

                location.CustomerName = l.Customer.Name;
                location.CustomerNotes = l.Customer.Notes;
                location.CustomerMemo = l.Customer.Memo;

                location.SalesRep = l.Customer.SalesRep;

                if (l.Customer.CustomerLogins != null)
                {
                    location.Emails = l.Customer.CustomerLogins
                        .Select(x => new CustomerLogin { Email = x.Email })
                        .ToList();
                }

                if (l.Customer.AddressGroups != null)
                {
                    location.AddressGroups = l.Customer.AddressGroups
                        .OrderBy(ag => ag.Name)
                        .Select(AddressGroupMapper.Map)
                        .ToList();
                }
            }

            return location;
        }
    }
};