using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Reshipments;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CPP.Data.Business.MultiOrder
{
    public partial class MultiOrderRepo
    {
        public async Task<bool> BulkCreateReshipmentFromAdmin(BulkReshipmentRequest request)
        {
            await using DB.CPPContext db = new(_options);

            var originalLocations = await db.MultiOrderLocations
                .Include(l => l.MultiOrderOrder)
                .Include(l => l.MultiOrderLocationItems)
                .Where(o => request.MultiOrderLocationIds.Any(id => id == o.LocationId))
                .ToListAsync();
            if (originalLocations.Count == 0)
            {
                return false;
            }

            var orderIds = originalLocations.Select(l => l.OrderId).Distinct().ToList();
            if (orderIds.Count > 1)
            {
                return false;
            }

            await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

            DB.Entities.MultiOrderOrder order = originalLocations[0].MultiOrderOrder;

            DB.Entities.MultiOrderOrder newOrder = new()
            {
                CustomerId = order.CustomerId,
                Name = order.Name,
                Memo = order.Memo,
                Email = order.Email,
                Phone = order.Phone,
                QuoteNumber = order.QuoteNumber, // todo confirm
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Status = MultiOrderStatus.ReadyToProcess.ToByte(),
                NetSuiteCustomerId = order.NetSuiteCustomerId,
                SpecialInstructions = request.SpecialInstructions,
                SalesRep = order.SalesRep,
                CustomCode = order.CustomCode,
                PurchaseOrder = order.PurchaseOrder,
                ConsolidatedByLocation = order.ConsolidatedByLocation,
                ConsolidatedByAddressGroup = order.ConsolidatedByAddressGroup,
                ConsolidatedByPurchaseOrder = order.ConsolidatedByPurchaseOrder,
                ManualUpload = order.ManualUpload,
                BillToEmailCC1 = order.BillToEmailCC1,
                BillToEmailCC2 = order.BillToEmailCC2,
                BillToEmailCC3 = order.BillToEmailCC3,
                BillToEmailCC4 = order.BillToEmailCC4,
                BillToEmailCC5 = order.BillToEmailCC5,
                BillingTermId = order.BillingTermId,
                CustomerType = order.CustomerType,
                InstallmentFrequency = order.InstallmentFrequency,
                InvoiceFrequency = order.InvoiceFrequency,
                DateToShipLater = order.DateToShipLater,
                OrderType = MultiOrderType.Reship.ToInt(),
            };

            db.Add(newOrder);
            await db.SaveChangesAsync();

            for (int i = 0; i < originalLocations.Count; i++)
            {
                DB.Entities.MultiOrderLocation originalLocation = originalLocations[i];

                DB.Entities.MultiOrderLocation newLocation = new()
                {
                    OrderId = newOrder.OrderId,
                    SubId = i + 1,
                    Name = originalLocation.Name,
                    Attention = originalLocation.Attention,
                    Address1 = originalLocation.Address1,
                    Address2 = originalLocation.Address2,
                    City = originalLocation.City,
                    State = originalLocation.State,
                    Zip = originalLocation.Zip,
                    ShippingCarrier = request.ShippingCarrier,
                    ShippingCost = request.ShippingCharge,
                    NeedsExport = true,
                    OriginalLocationId = originalLocation.LocationId,
                };

                db.Add(newLocation);
                await db.SaveChangesAsync();

                List<DB.Entities.MultiOrderLocationItem> newLocationItems = new();

                foreach (DB.Entities.MultiOrderLocationItem locationItem in originalLocation.MultiOrderLocationItems)
                {
                    DB.Entities.MultiOrderLocationItem newLocationItem = new()
                    {
                        LocationId = newLocation.LocationId,
                        Item = locationItem.Item,
                        Description = locationItem.Description,
                        Quantity = locationItem.Quantity,
                        Price = decimal.Zero,
                    };
                    newLocationItems.Add(newLocationItem);
                }

                await db.AddRangeAsync(newLocationItems);
                await db.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return true;
        }

        public async Task<bool> CreateReshipmentFromAdmin(ReshipmentRequest request)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.MultiOrderLocation location = await db.MultiOrderLocations
                .Include(l => l.MultiOrderOrder)
                .Include(l => l.MultiOrderLocationItems)
                .Where(l => l.LocationId == request.MultiOrderLocationId)
                .FirstOrDefaultAsync();
            if (location == null)
            {
                return false;
            }

            if (request.Items.Count > 0)
            {
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

                DB.Entities.MultiOrderOrder order = location.MultiOrderOrder;

                DB.Entities.MultiOrderOrder newOrder = new()
                {
                    CustomerId = order.CustomerId,
                    Name = order.Name,
                    Memo = order.Memo,
                    Email = order.Email,
                    Phone = order.Phone,
                    QuoteNumber = order.QuoteNumber, // todo confirm
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    Status = MultiOrderStatus.ReadyToProcess.ToByte(),
                    NetSuiteCustomerId = order.NetSuiteCustomerId,
                    SpecialInstructions = request.SpecialInstructions,
                    SalesRep = order.SalesRep,
                    CustomCode = order.CustomCode,
                    PurchaseOrder = order.PurchaseOrder,
                    ConsolidatedByLocation = order.ConsolidatedByLocation,
                    ConsolidatedByAddressGroup = order.ConsolidatedByAddressGroup,
                    ConsolidatedByPurchaseOrder = order.ConsolidatedByPurchaseOrder,
                    ManualUpload = order.ManualUpload,
                    BillToEmailCC1 = order.BillToEmailCC1,
                    BillToEmailCC2 = order.BillToEmailCC2,
                    BillToEmailCC3 = order.BillToEmailCC3,
                    BillToEmailCC4 = order.BillToEmailCC4,
                    BillToEmailCC5 = order.BillToEmailCC5,
                    BillingTermId = order.BillingTermId,
                    CustomerType = order.CustomerType,
                    InstallmentFrequency = order.InstallmentFrequency,
                    InvoiceFrequency = order.InvoiceFrequency,
                    DateToShipLater = order.DateToShipLater,
                    OrderType = MultiOrderType.Reship.ToInt(),
                };

                db.Add(newOrder);
                await db.SaveChangesAsync();

                DB.Entities.MultiOrderLocation newLocation = new()
                {
                    OrderId = newOrder.OrderId,
                    SubId = 1,
                    Name = request.Name,
                    Attention = request.Attention,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    City = request.City,
                    State = request.State,
                    Zip = request.Zip,
                    ShippingCarrier = request.ShippingCarrier,
                    ShippingCost = request.ShippingCharge,
                    NeedsExport = true,
                    OriginalLocationId = location.LocationId,
                };

                db.Add(newLocation);
                await db.SaveChangesAsync();

                List<DB.Entities.MultiOrderLocationItem> newLocationItems = new();

                foreach (ReshipmentRequestItem requestItem in request.Items)
                {
                    DB.Entities.MultiOrderLocationItem locationItem =
                        location.MultiOrderLocationItems.FirstOrDefault(i => i.LocationItemId == requestItem.ItemId);
                    if (locationItem == null)
                    {
                        continue;
                    }

                    DB.Entities.MultiOrderLocationItem newLocationItem = new()
                    {
                        LocationId = newLocation.LocationId,
                        Item = locationItem.Item,
                        Description = locationItem.Description,
                        Quantity = requestItem.Quantity,
                        Price = decimal.Zero,
                    };
                    newLocationItems.Add(newLocationItem);
                }

                await db.AddRangeAsync(newLocationItems);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            return true;
        }
    }
}
