using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CPP.Data.DB;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Tasks
{
    public class TrackingActions
    {
        private readonly DbContextOptions<CPPContext> _options;
        private readonly ITrackingService _trackingService;

        public TrackingActions(
            DbContextOptions<CPPContext> options,
            ITrackingService trackingService)
        {
            _options = options;
            _trackingService = trackingService;
        }

        public async Task<bool> SendOrders()
        {
            return await SendShippedOrders();
        }

        private async Task<bool> SendShippedOrders()
        {
            await using CPPContext db = new(_options);

            var orders = await db.ShippedOrders
                .Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType))
                .Where(o => o.DoNotTrack != true &&
                            string.IsNullOrEmpty(o.TrackingId) &&
                            !string.IsNullOrEmpty(o.TrackingNumber))
                .OrderByDescending(o => o.DateProcessed)
                .ToListAsync();

            foreach (DB.Entities.ShippedOrder order in orders)
            {
                TrackingDto tracking = _trackingService.GetOrCreateTracking(order.TrackingNumber);
                if (!string.IsNullOrWhiteSpace(tracking?.Id))
                {
                    order.TrackingId = tracking.Id;

                    order.TrackingUpdatedAt = tracking.UpdatedAtDate;
                    order.TrackingCarrier = tracking.Carrier;
                    order.TrackingStatus = tracking.TrackingStatus.ToInt();
                    order.TrackingDeliveryDate = tracking.DeliveryDate;

                    // save record asap for further processing
                    db.Update(order);
                    await db.SaveChangesAsync();
                }
            }

            return true;
        }
    }
}
