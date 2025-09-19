using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using CPP.Data.Business.NetSuite;
using Newtonsoft.Json;

namespace CPP.Data.DB.Entities
{
    public partial class LocationItem : INetSuiteOrderItem
    {
        public LocationItem()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long LocationItemId { get; set; }

        public long LocationId { get; set; }

        public int? ItemId { get; set; }

        public string Item { get; set; }

        public short Quantity { get; set; }

        public string Description { get; set; }

        public string CustomCode { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Location Location { get; set; }

        #endregion

        [JsonIgnore]
        [NotMapped]
        public short Qty => Quantity;

        [JsonIgnore]
        [NotMapped]
        public decimal? Price => 0;

        [JsonIgnore]
        [NotMapped]
        public INetSuiteOrder? Order => null;

    }
}
