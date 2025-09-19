using System;

namespace CPP.Data.Business.Tracking
{
    public enum TrackingStatus
    {
        ShipmentCreated,
        InTransit,
        Delivered,
        CannotBeDelivered,
        Expired,
        ReshipmentCreated,
        Returned
    }

    public static class TrackingStatusExtensions
    {
        public static TrackingStatus? ToTrackingStatusEnum(this int? trackingStatus)
        {
            return (TrackingStatus?) trackingStatus;
        }

        public static int ToInt(this TrackingStatus trackingStatus)
        {
            return (int) trackingStatus;
        }

        public static string ToStringCustom(this TrackingStatus? trackingStatus) =>
            trackingStatus.HasValue
                ? trackingStatus.Value.ToStringCustom()
                : string.Empty;


        public static string ToStringCustom(this TrackingStatus trackingStatus) =>
                trackingStatus switch
                {
                    TrackingStatus.ShipmentCreated => "Shipment created",
                    TrackingStatus.InTransit => "In transit",
                    TrackingStatus.Delivered => "Delivered",
                    TrackingStatus.CannotBeDelivered => "Lost/Damaged/Other",
                    TrackingStatus.Expired => "Expired",
                    TrackingStatus.ReshipmentCreated => "Reshipment created",
                    TrackingStatus.Returned => "Returned",
                    _ => throw new ArgumentOutOfRangeException(nameof(TrackingStatus)),
                };
    }
}
