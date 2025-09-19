using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class LocationInitialAddress
    {
        public LocationInitialAddress()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public int LocationInitialAddressId { get; set; }

        public long LocationId { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Location Location { get; set; }

        #endregion

    }
}
