using System;
using System.Globalization;
using System.Linq;

using AftershipAPI;
using AftershipAPI.Enums;

using CPP.Data.Business.Tracking;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Newtonsoft.Json.Linq;

namespace CPP.Data.Integrations.AfterShip
{
    internal class AfterShipService : ITrackingService
    {
        private readonly ILogger<AfterShipService> _logger;
        private readonly AfterShipOptions _options;

        public AfterShipService(
            ILogger<AfterShipService> logger,
            IOptions<AfterShipOptions> options)
        {
            _logger = logger;
            _options = options.Value;
        }

        public TrackingDto GetOrCreateTracking(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                return default;
            }

            ConnectionAPI connection = new(_options.ApiKey);

            ParametersTracking parameters = new()
            {
                limit = 1,
            };
            parameters.addTrackingNumber(trackingNumber);

            try
            {
                return Map(connection.getTrackings(parameters)?.FirstOrDefault() ??
                           connection.createTracking(new Tracking(trackingNumber)));
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{nameof(GetOrCreateTracking)} - {e.Message}");

                return default;
            }
        }

        public TrackingDto Map(object trackingObj)
        {
            if (trackingObj == null)
            {
                return null;
            }

            Tracking tracking = null;

            try
            {
                tracking = new Tracking(JObject.FromObject(trackingObj));
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
            }

            return Map(tracking);
        }

        private static TrackingDto Map(Tracking tracking)
        {
            if (tracking == null)
            {
                return null;
            }

            return new TrackingDto
            {
                Id = tracking.id,
                UpdatedAtDate = tracking.updatedAt,
                Carrier = tracking.slug?.ToUpperInvariant(),
                TrackingStatus = MapStatus(tracking.tag, tracking.subtag),
                DeliveryDate = ParseDate(tracking.shipmentDeliveryDate),
            };
        }

        private static TrackingStatus MapStatus(StatusTag tag, string subtag) => tag switch
        {
            StatusTag.Pending => TrackingStatus.InTransit,
            StatusTag.InfoReceived => TrackingStatus.InTransit,
            StatusTag.InTransit => TrackingStatus.InTransit,
            StatusTag.OutForDelivery => TrackingStatus.InTransit,
            StatusTag.AttemptFail => TrackingStatus.CannotBeDelivered,
            StatusTag.Delivered => TrackingStatus.Delivered,
            StatusTag.Exception when SubtagCodes.Returned.Contains(subtag, StringComparer.OrdinalIgnoreCase) =>
                TrackingStatus.Returned,
            StatusTag.Exception => TrackingStatus.CannotBeDelivered,
            StatusTag.Expired => TrackingStatus.Expired,
            StatusTag.AvailableForPickup => TrackingStatus.Delivered,
            _ => throw new ArgumentOutOfRangeException(nameof(tag)),
        };

        private static DateTime? ParseDate(string dateString)
        {
            // check US based format first
            if (DateTime.TryParseExact(dateString, "MM/dd/yyyy HH:mm:ss", null, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            if (DateTime.TryParse(dateString, out date))
            {
                return date;
            }

            return null;
        }
    }
}
