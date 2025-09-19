using System;
using System.Threading.Tasks;

using CPP.Data.Business.ShippedOrders;

namespace CPP.Data.Integrations.Shipments
{
    internal class ShipmentConfirmationService : IShipmentConfirmationService
    {
        private readonly IDataService _db;

        public ShipmentConfirmationService(IDataService db)
        {
            _db = db;
        }

        public async Task<Guid?> GetConfirmationId(long orderId)
        {
            DB.Entities.ShippedOrderConfirmation confirmation =
                await _db.ShippedOrders.GetConfirmationByOrderId(orderId) ??
                await _db.ShippedOrders.AddConfirmation(orderId);

            return confirmation?.ConfirmationId;
        }

        public async Task<bool> ConfirmShipment(Guid confirmationId)
        {
            DB.Entities.ShippedOrderConfirmation confirmation =
                await _db.ShippedOrders.GetConfirmationById(confirmationId);
            if (confirmation == null)
            {
                return false;
            }

            confirmation =
                await _db.ShippedOrders.UpdateConfirmation(confirmation, ShippedOrderConfirmationStatus.Confirmed);

            return confirmation?.Status == ShippedOrderConfirmationStatus.Confirmed.ToInt();
        }

        public async Task<bool> ConfirmShipment(long orderId)
        {
            DB.Entities.ShippedOrderConfirmation confirmation =
                await _db.ShippedOrders.GetConfirmationByOrderId(orderId);

            if (confirmation == null)
            {
                confirmation = await _db.ShippedOrders.AddConfirmation(
                    orderId,
                    ShippedOrderConfirmationStatus.Confirmed);
            }
            else
            {
                confirmation = await _db.ShippedOrders.UpdateConfirmation(
                    confirmation,
                    ShippedOrderConfirmationStatus.Confirmed);
            }

            return confirmation?.Status == ShippedOrderConfirmationStatus.Confirmed.ToInt();
        }
    }
}
