using System.Collections.Generic;

namespace CPP.Data.Business.MultiOrder
{
    public class ShippedOrderWithItems : ShippedOrder
    {
        public List<DB.Entities.MultiOrderLocationItem> Items { get; set; }
    }
}
