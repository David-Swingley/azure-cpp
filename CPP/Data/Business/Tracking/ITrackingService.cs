namespace CPP.Data.Business.Tracking
{
    public interface ITrackingService
    {
        TrackingDto GetOrCreateTracking(string trackingNumber);

        TrackingDto Map(object trackingObj);
    }
}
