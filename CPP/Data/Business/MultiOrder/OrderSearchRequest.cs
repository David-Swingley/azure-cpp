namespace CPP.Data.Business.MultiOrder
{
    public class OrderSearchRequest
    {
        public string Query { get; set; }

        public int? Status { get; set; }

        public MultiOrderType? Type { get; set; }
    }
}
