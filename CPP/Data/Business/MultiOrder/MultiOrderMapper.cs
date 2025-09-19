using System.Linq;

namespace CPP.Data.Business.MultiOrder
{
    public static class MultiOrderMapper
    {
        public static Order Map(DB.Entities.MultiOrderOrder o)
        {
            Order order = new()
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                Name = o.Name,
                Memo = o.Memo,
                Email = o.Email,
                Phone = o.Phone,
                QuoteNumber = o.QuoteNumber,
                InvoiceNumber = o.InvoiceNumber,
                Status = o.Status,
                NetSuiteCustomerId = o.NetSuiteCustomerId,
                SpecialInstructions = o.SpecialInstructions,
                SalesRep = o.SalesRep,
                CustomCode = o.CustomCode,
                PurchaseOrder = o.PurchaseOrder,
                ConsolidatedByLocation = o.ConsolidatedByLocation,
                ConsolidatedByAddressGroup = o.ConsolidatedByAddressGroup,
                ConsolidatedByPurchaseOrder = o.ConsolidatedByPurchaseOrder,
                ManualUpload = o.ManualUpload,
                BillToEmailCC1 = o.BillToEmailCC1,
                BillToEmailCC2 = o.BillToEmailCC2,
                BillToEmailCC3 = o.BillToEmailCC3,
                BillToEmailCC4 = o.BillToEmailCC4,
                BillToEmailCC5 = o.BillToEmailCC5,
                BillingTermId = o.BillingTermId,
                CustomerType = o.CustomerType,
                InstallmentFrequency = o.InstallmentFrequency,
                InvoiceFrequency = o.InvoiceFrequency,
                DateToShipLater = o.DateToShipLater,
            };

            if (o.Customer != null)
            {
                order.CustomerNotes = o.Customer.Notes;
                order.CustomerSystemOrigin = o.Customer.SystemOrigin;
            }

            if (o.MultiOrderLocations != null)
            {
                order.Locations = o.MultiOrderLocations.OrderBy(x => x.SubId).ToList();
            }

            return order;
        }
    }
}
