using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Shipment
    {
        public Shipment()
        {
            #region Generated Constructor
            ShipmentQueues = new HashSet<ShipmentQueue>();
            #endregion
        }

        #region Generated Properties
        public long ShipmentId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ItemGroupIDs { get; set; }

        public string ItemIDs { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? LastRunDate { get; set; }

        public string QtrState { get; set; }

        public string QtrMonth { get; set; }

        public short? QtrYear { get; set; }

        public string QtrReason { get; set; }

        public string QtrDescription { get; set; }

        public bool ShowOnHomepage { get; set; }

        public bool EmailSent { get; set; }

        public string EmailTemplate { get; set; }

        public DateTime? EmailDate { get; set; }

        public string EmailSentTo { get; set; }

        public string EmailSentToFailed { get; set; }

        public bool EmailRequested { get; set; }

        public string ComplianceCode { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<ShipmentQueue> ShipmentQueues { get; set; }

        #endregion

    }
}
