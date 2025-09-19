using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.ShippedOrders
{
    public partial class ShippedOrderRepo
    {
        public async Task<DB.Entities.ShippedOrderConfirmation> GetConfirmationById(Guid confirmationId)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.ShippedOrderConfirmations
                .Where(x => x.ConfirmationId == confirmationId)
                .FirstOrDefaultAsync();
        }

        public async Task<DB.Entities.ShippedOrderConfirmation> GetConfirmationByOrderId(long orderId)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.ShippedOrderConfirmations
                .Where(x => x.ShippedOrderId == orderId)
                .FirstOrDefaultAsync();
        }

        public async Task<DB.Entities.ShippedOrderConfirmation> AddConfirmation(
            long orderId,
            ShippedOrderConfirmationStatus? confirmationStatus = null)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ShippedOrder shippedOrder = await db.ShippedOrders
                .Where(x => x.ShippedOrderId == orderId)
                .FirstOrDefaultAsync();
            if (shippedOrder == null)
            {
                return null;
            }

            DB.Entities.ShippedOrderConfirmation confirmation = new()
            {
                ShippedOrderId = orderId,
            };
            if (confirmationStatus.HasValue)
            {
                confirmation.Status = confirmationStatus.Value.ToInt();
            }

            db.ShippedOrderConfirmations.Add(confirmation);
            await db.SaveChangesAsync();

            return confirmation;
        }

        public async Task<DB.Entities.ShippedOrderConfirmation> UpdateConfirmation(
            DB.Entities.ShippedOrderConfirmation confirmation,
            ShippedOrderConfirmationStatus confirmationStatus)
        {
            if (confirmation == null)
            {
                return null;
            }

            if (confirmation.Status == ShippedOrderConfirmationStatus.Confirmed.ToInt())
            {
                return confirmation;
            }

            await using var db = new DB.CPPContext(_options);

            confirmation.Status = confirmationStatus.ToInt();

            db.Update(confirmation);
            await db.SaveChangesAsync();

            return confirmation;
        }
    }
}
