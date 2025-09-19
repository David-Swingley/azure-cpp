using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class PDFShipment
    {
        public PDFShipment()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long PDFShipmentId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string State { get; set; }

        public bool EmailSent { get; set; }

        public string EmailTemplate { get; set; }

        #endregion

        #region Generated Relationships
        #endregion

    }
}
