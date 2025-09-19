using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

using CPP.Data.Business.NetSuite;
using Newtonsoft.Json;

namespace CPP.Data.DB.Entities
{
    public partial class ShippedOrderItem : INetSuiteOrderItem
    {
        public ShippedOrderItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ShippedOrderItemId { get; set; }

        public long ShippedOrderId { get; set; }

        public int? ItemId { get; set; }

        public string Item { get; set; }

        public short Quantity { get; set; }

        public string Description { get; set; }

        public string CustomCode { get; set; }

        public decimal? Price { get; set; }

        public INetSuiteOrder Order => ShippedOrder; 

        public short Qty => Quantity;

        #endregion

        #region Generated Relationships
        public virtual ShippedOrder ShippedOrder { get; set; }

        #endregion

    }
}
