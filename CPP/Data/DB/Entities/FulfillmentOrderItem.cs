using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

using Newtonsoft.Json;

using CPP.Data.Business.NetSuite;

namespace CPP.Data.DB.Entities
{
    public partial class FulfillmentOrderItem : INetSuiteOrderItem
    {
        public FulfillmentOrderItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long FulfillmentOrderItemId { get; set; }

        public long FulfillmentOrderId { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        #endregion

        #region Generated Relationships
        public virtual FulfillmentOrder FulfillmentOrder { get; set; }

        #endregion

        [JsonIgnore]
        [NotMapped]
        public Business.FulfillmentOrders.FulfillmentOrder Parent { get; set; }

        [JsonIgnore]
        [NotMapped]
        public short Qty => (short)Quantity;

        [JsonIgnore]
        [NotMapped]
        public decimal? Price => 0;

        [JsonIgnore]
        [NotMapped]
        public INetSuiteOrder Order => Parent;
    }
}
