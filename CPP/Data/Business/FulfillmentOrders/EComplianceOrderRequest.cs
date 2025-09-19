using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.FulfillmentOrders
{
    public class EComplianceOrderRequest
    {
        [Required]
        public long CustomerId { get; set; }

        public bool Renewal { get; set; }
    }
}
