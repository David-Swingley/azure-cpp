using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Location
    {
        public Location()
        {
            #region Generated Constructor
            FulfillmentOrders = new HashSet<FulfillmentOrder>();
            LocationInitialAddresses = new HashSet<LocationInitialAddress>();
            LocationItems = new HashSet<LocationItem>();
            NotificationHistories = new HashSet<NotificationHistory>();
            ReplacementOrders = new HashSet<ReplacementOrder>();
            Reshipments = new HashSet<Reshipment>();
            ShipmentQueues = new HashSet<ShipmentQueue>();
            ShippedOrders = new HashSet<ShippedOrder>();
            UpdateOrders = new HashSet<UpdateOrder>();
            #endregion

            // DO NOT DELETE TO MAKE JsonPatch WORK!
            LocationItems = new List<LocationItem>();
            LocationInitialAddresses = new List<LocationInitialAddress>();
        }

        #region Generated Properties
        public long LocationId { get; set; }

        public long CustomerId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string InvoiceNumber { get; set; }

        public byte? PlanYear { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Phone { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateModifed { get; set; }

        public byte Status { get; set; }

        public string SpecialInstructions { get; set; }

        public DateTime? AddressUpdateDate { get; set; }

        public string ShippingCarrier { get; set; }

        public bool IsBadAddress { get; set; }

        public bool IsRenewalRequested { get; set; }

        public DateTime? DateToShip { get; set; }

        public bool IsImported { get; set; }

        public bool? HasInitialAddress { get; set; }

        public bool? IsOnHold { get; set; }

        public bool? NeedsExport { get; set; }

        public bool? IsRenewal { get; set; }

        public DateTime? OriginalSubscriptionDate { get; set; }

        public string CustomCode { get; set; }

        public DateTime? InactiveDate { get; set; }

        [Obsolete("Use AddressGroupId instead")]
        public string AddressBillingGroup { get; set; }

        public string PurchaseOrder { get; set; }

        public int LocationType { get; set; }

        public decimal? ShippingCost { get; set; }

        public decimal? ShippingCostFulfillment { get; set; }

        public string ShippingCarrierFulfillment { get; set; }

        public long? AddressGroupId { get; set; }

        public string QRCodeEmail { get; set; }

        public string BillToEmail { get; set; }

        public string BillToEmailCC1 { get; set; }

        public string BillToEmailCC2 { get; set; }

        public string BillToEmailCC3 { get; set; }

        public string BillToEmailCC4 { get; set; }
        
        public string BillToEmailCC5 { get; set; }
        
        #endregion

        #region Generated Relationships
        public virtual AddressGroup AddressGroup { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual ICollection<FulfillmentOrder> FulfillmentOrders { get; set; }

        public virtual ICollection<LocationInitialAddress> LocationInitialAddresses { get; set; }

        public virtual ICollection<LocationItem> LocationItems { get; set; }

        public virtual ICollection<NotificationHistory> NotificationHistories { get; set; }

        public virtual ICollection<ReplacementOrder> ReplacementOrders { get; set; }

        public virtual ICollection<Reshipment> Reshipments { get; set; }

        public virtual ICollection<ShipmentQueue> ShipmentQueues { get; set; }

        public virtual ICollection<ShippedOrder> ShippedOrders { get; set; }

        public virtual ICollection<UpdateOrder> UpdateOrders { get; set; }

        #endregion

    }
}
