using System;
using System.Collections.Generic;

using Newtonsoft.Json;

using CPP.Data.Business.NetSuite;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPP.Data.DB.Entities
{
    public partial class ReplacementOrderItem : INetSuiteOrderItem
    {
        public ReplacementOrderItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public int ReplacementOrderItemId { get; set; }

        public long ReplacementOrderId { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        public decimal? Price { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ReplacementOrder ReplacementOrder { get; set; }

        #endregion

        [JsonIgnore]
        [NotMapped]
        public Business.Replacements.ReplacementOrder Parent { get; set; }

        [JsonIgnore]
        [NotMapped]
        public short Qty => (short)Quantity;

        [JsonIgnore]
        [NotMapped]
        public INetSuiteOrder Order => Parent;

    }
}
