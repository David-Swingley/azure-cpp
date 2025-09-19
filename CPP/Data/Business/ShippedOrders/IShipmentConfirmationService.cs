using System;
using System.Threading.Tasks;

namespace CPP.Data.Business.ShippedOrders
{
    public interface IShipmentConfirmationService
    {
        Task<Guid?> GetConfirmationId(long orderId);

        Task<bool> ConfirmShipment(Guid confirmationId);

        Task<bool> ConfirmShipment(long orderId);
    }
}
