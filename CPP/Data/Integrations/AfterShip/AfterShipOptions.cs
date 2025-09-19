namespace CPP.Data.Integrations.AfterShip
{
    public class AfterShipOptions
    {
        public static readonly string SectionKey = "AfterShip";

        public string ApiKey { get; init; }

        public string WebhookSecret { get; init; }

        public string[] WebhookIPs { get; init; }
    }
}
