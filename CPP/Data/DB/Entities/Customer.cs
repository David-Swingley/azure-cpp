using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Customer
    {
        public Customer()
        {
            #region Generated Constructor
            AddressGroups = new HashSet<AddressGroup>();
            AutoItems = new HashSet<AutoItem>();
            CustomerEmployeePDFs = new HashSet<CustomerEmployeePDF>();
            CustomerLogins = new HashSet<CustomerLogin>();
            FulfillmentOrders = new HashSet<FulfillmentOrder>();
            Locations = new HashSet<Location>();
            MultiOrderOrders = new HashSet<MultiOrderOrder>();
            NotificationHistories = new HashSet<NotificationHistory>();
            PricingHistories = new HashSet<PricingHistory>();
            PricingItems = new HashSet<PricingItem>();
            Pricings = new HashSet<Pricing>();
            ReplacementOrders = new HashSet<ReplacementOrder>();
            Reshipments = new HashSet<Reshipment>();
            ShippedOrders = new HashSet<ShippedOrder>();
            UpdateOrders = new HashSet<UpdateOrder>();
            #endregion
        }

        #region Generated Properties
        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Memo { get; set; }

        public string DefaultShippingCarrier { get; set; }

        public bool Active { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateModified { get; set; }

        public bool EmailRenewals { get; set; }

        public bool IsProRated { get; set; }

        public string IntranetKey { get; set; }

        public bool EmailTracking { get; set; }

        public bool? RequireReplacementApproval { get; set; }

        public string CustomCode { get; set; }

        public byte? DefaultPlanYear { get; set; }

        public string Notes { get; set; }

        public bool? UseAutoAddons { get; set; }

        public string TelecommuteStates { get; set; }

        public string TelecommuteStatesSpanish { get; set; }

        public DateTime? TelecommuteRenewalDate { get; set; }

        public DateTime? DateInactive { get; set; }

        public string EmployeePDFEmail { get; set; }

        public bool? IsDistributor { get; set; }

        public string TelecommuteProvinces { get; set; }

        public string TelecommuteProvincesFrench { get; set; }

        public string SalesRep { get; set; }

        public bool EmailShipments { get; set; }

        public bool ManualUpload { get; set; }

        public DateTime? SubscriptionEndDate { get; set; }

        public int BillingTermId { get; set; }

        public string BillToEmail { get; set; }

        public string BillToEmailCC1 { get; set; }

        public string BillToEmailCC2 { get; set; }

        public string BillToEmailCC3 { get; set; }

        public string BillToEmailCC4 { get; set; }

        public string BillToEmailCC5 { get; set; }

        public int? InstallmentFrequency { get; set; }

        public byte? InvoiceFrequency { get; set; }

        public bool ConsolidatedByLocation { get; set; }

        public bool ConsolidatedByAddressGroup { get; set; }

        public bool ConsolidatedByPurchaseOrder { get; set; }

        public int CustomerType { get; set; }

        public string OutsolveId { get; set; }

        public string BlanketPurchaseOrder { get; set; }

        public int TelecommuteRenewalYears { get; set; }

        public int SystemOrigin { get; set; }

        #endregion

        #region Generated Relationships
        public virtual ICollection<AddressGroup> AddressGroups { get; set; }

        public virtual ICollection<AutoItem> AutoItems { get; set; }

        public virtual ICollection<CustomerEmployeePDF> CustomerEmployeePDFs { get; set; }

        public virtual ICollection<CustomerLogin> CustomerLogins { get; set; }

        public virtual ICollection<FulfillmentOrder> FulfillmentOrders { get; set; }

        public virtual ICollection<Location> Locations { get; set; }

        public virtual ICollection<MultiOrderOrder> MultiOrderOrders { get; set; }

        public virtual ICollection<NotificationHistory> NotificationHistories { get; set; }

        public virtual ICollection<PricingHistory> PricingHistories { get; set; }

        public virtual ICollection<PricingItem> PricingItems { get; set; }

        public virtual ICollection<Pricing> Pricings { get; set; }

        public virtual ICollection<ReplacementOrder> ReplacementOrders { get; set; }

        public virtual ICollection<Reshipment> Reshipments { get; set; }

        public virtual ICollection<ShippedOrder> ShippedOrders { get; set; }

        public virtual ICollection<UpdateOrder> UpdateOrders { get; set; }
        
        #endregion

    }
}
