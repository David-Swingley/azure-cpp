using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class ShipmentQueue
    {
        public ShipmentQueue()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ShipmentQueueId { get; set; }

        public long LocationId { get; set; }

        public long ShipmentId { get; set; }

        public bool IsVerified { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Location Location { get; set; }

        public virtual Shipment Shipment { get; set; }

        #endregion

    }
}
