using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CPP.Data.DB
{
    public partial class CPPContext : DbContext
    {
        public CPPContext(DbContextOptions<CPPContext> options)
            : base(options)
        {
        }

        #region Generated Properties
        public virtual DbSet<CPP.Data.DB.Entities.AddressGroup> AddressGroups { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.AutoItemMapping> AutoItemMappings { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.AutoItem> AutoItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.AutoItemZip> AutoItemZips { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.BillingTerm> BillingTerms { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.CustomerEmployeePDF> CustomerEmployeePDFs { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.CustomerLogin> CustomerLogins { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Customer> Customers { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Dashboard> Dashboards { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.EmailLog> EmailLogs { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.EmployeePDFShipment> EmployeePDFShipments { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.FulfillmentOrderItem> FulfillmentOrderItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.FulfillmentOrder> FulfillmentOrders { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ItemGroupMapping> ItemGroupMappings { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ItemGroup> ItemGroups { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Item> Items { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.LocationInitialAddress> LocationInitialAddresses { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.LocationItem> LocationItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Location> Locations { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Menu> Menus { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderAutoItemMapping> MultiOrderAutoItemMappings { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderAutoItem> MultiOrderAutoItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderAutoItemZip> MultiOrderAutoItemZips { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderItem> MultiOrderItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderLocationItem> MultiOrderLocationItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderLocation> MultiOrderLocations { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.MultiOrderOrder> MultiOrderOrders { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.NetSuiteExportFileLog> NetSuiteExportFileLogs { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.NotificationHistory> NotificationHistories { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.PDFShipment> PDFShipments { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.PricingHistory> PricingHistories { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.PricingItem> PricingItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Pricing> Pricings { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ReplacementOrderItem> ReplacementOrderItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ReplacementOrder> ReplacementOrders { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ReshipmentItem> ReshipmentItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Reshipment> Reshipments { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Return> Returns { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Role> Roles { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ScheduledTask> ScheduledTasks { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Session> Sessions { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ShipmentQueue> ShipmentQueues { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.Shipment> Shipments { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ShippedOrderConfirmation> ShippedOrderConfirmations { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ShippedOrderItem> ShippedOrderItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.ShippedOrder> ShippedOrders { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.System> Systems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.TaxRate> TaxRates { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.UpdateOrderItem> UpdateOrderItems { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.UpdateOrder> UpdateOrders { get; set; }

        public virtual DbSet<CPP.Data.DB.Entities.User> Users { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Generated Configuration
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.AddressGroupMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.AutoItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.AutoItemMappingMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.AutoItemZipMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.BillingTermMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.CustomerEmployeePDFMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.CustomerLoginMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.CustomerMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.DashboardMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.EmailLogMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.EmployeePDFShipmentMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.FulfillmentOrderItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.FulfillmentOrderMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ItemGroupMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ItemGroupMappingMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.LocationInitialAddressMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.LocationItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.LocationMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MenuMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderAutoItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderAutoItemMappingMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderAutoItemZipMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderLocationItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderLocationMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.MultiOrderOrderMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.NetSuiteExportFileLogMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.NotificationHistoryMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.PDFShipmentMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.PricingHistoryMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.PricingItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.PricingMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ReplacementOrderItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ReplacementOrderMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ReshipmentItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ReshipmentMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ReturnMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.RoleMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ScheduledTaskMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.SessionMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ShipmentMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ShipmentQueueMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ShippedOrderConfirmationMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ShippedOrderItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.ShippedOrderMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.SystemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.TaxRateMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.UpdateOrderItemMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.UpdateOrderMap());
            modelBuilder.ApplyConfiguration(new CPP.Data.DB.Mapping.UserMap());
            #endregion
        }
    }
}
