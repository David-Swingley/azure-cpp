using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class MultiOrderOrder
    {
        public MultiOrderOrder()
        {
            #region Generated Constructor
            MultiOrderLocations = new HashSet<MultiOrderLocation>();
            #endregion

            MultiOrderLocations = new List<MultiOrderLocation>();
        }

        #region Generated Properties
        public long OrderId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string QuoteNumber { get; set; }

        public string InvoiceNumber { get; set; }

        public byte Status { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateModified { get; set; }

        public DateTime? DateReadyToProcess { get; set; }

        public DateTime? DateReadyToShip { get; set; }

        public string NetSuiteCustomerId { get; set; }

        public string SpecialInstructions { get; set; }

        public string SalesRep { get; set; }

        public string PurchaseOrder { get; set; }

        public string CustomCode { get; set; }

        public string BillToEmailCC1 { get; set; }

        public string BillToEmailCC2 { get; set; }

        public string BillToEmailCC3 { get; set; }

        public string BillToEmailCC4 { get; set; }

        public string BillToEmailCC5 { get; set; }

        public int BillingTermId { get; set; }

        public int CustomerType { get; set; }

        public byte InvoiceFrequency { get; set; }

        public DateTime? DateToShipLater { get; set; }

        public bool ConsolidatedByLocation { get; set; }

        public int OrderType { get; set; }

        public long? CustomerId { get; set; }

        public bool ConsolidatedByAddressGroup { get; set; }

        public bool ConsolidatedByPurchaseOrder { get; set; }

        public int? InstallmentFrequency { get; set; }

        public bool ManualUpload { get; set; }

        public string Memo { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        public virtual ICollection<MultiOrderLocation> MultiOrderLocations { get; set; }

        #endregion

    }
}
