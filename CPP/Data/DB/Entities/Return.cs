using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Return
    {
        public Return()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long ReturnsId { get; set; }

        public string OrderNumber { get; set; }

        public string System { get; set; }

        public DateTime StatusDate { get; set; }

        public string Email { get; set; }

        public string TrackingNumber { get; set; }

        public string Company { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Status { get; set; }

        public bool IsProcessed { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
