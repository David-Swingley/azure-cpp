namespace CPP.Data.Business.NetSuite
{
    public interface INetSuiteOrderItem
    {
        public string Item { get; }

        public short Qty { get; }

        public string Description { get; }

        public INetSuiteOrder? Order { get; }

        public decimal? Price { get; }
    }
}