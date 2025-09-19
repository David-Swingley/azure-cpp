using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class FulfillmentOrderMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.FulfillmentOrder>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.FulfillmentOrder> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("FulfillmentOrder", "dbo");

            // key
            builder.HasKey(t => t.FulfillmentOrderId);

            // properties
            builder.Property(t => t.FulfillmentOrderId)
                .IsRequired()
                .HasColumnName("FulfillmentOrderId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint");

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.FulfillmentOrderType)
                .IsRequired()
                .HasColumnName("FulfillmentOrderType")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.RequestDate)
                .IsRequired()
                .HasColumnName("RequestDate")
                .HasColumnType("datetime2");

            builder.Property(t => t.IsProcessed)
                .IsRequired()
                .HasColumnName("IsProcessed")
                .HasColumnType("bit");

            builder.Property(t => t.ProcessedDate)
                .HasColumnName("ProcessedDate")
                .HasColumnType("datetime2");

            builder.Property(t => t.InvoiceNumber)
                .HasColumnName("InvoiceNumber")
                .HasColumnType("nvarchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Attention)
                .HasColumnName("Attention")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address1)
                .IsRequired()
                .HasColumnName("Address1")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address2)
                .HasColumnName("Address2")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.City)
                .IsRequired()
                .HasColumnName("City")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.State)
                .IsRequired()
                .HasColumnName("State")
                .HasColumnType("nvarchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Zip)
                .IsRequired()
                .HasColumnName("Zip")
                .HasColumnType("nvarchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.Phone)
                .HasColumnName("Phone")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.SpecialInstructions)
                .HasColumnName("SpecialInstructions")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.ShippingCarrier)
                .HasColumnName("ShippingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.AddressBillingGroup)
                .HasColumnName("AddressBillingGroup")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.PurchaseOrder)
                .HasColumnName("PurchaseOrder")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.ShippingCost)
                .HasColumnName("ShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.IsRenewal)
                .IsRequired()
                .HasColumnName("IsRenewal")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.AddressGroupId)
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.AddressGroup)
                .WithMany(t => t.FulfillmentOrders)
                .HasForeignKey(d => d.AddressGroupId)
                .HasConstraintName("FK_FulfillmentOrder_AddressGroup");

            builder.HasOne(t => t.Customer)
                .WithMany(t => t.FulfillmentOrders)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_FulfillmentOrder_Customer");

            builder.HasOne(t => t.Location)
                .WithMany(t => t.FulfillmentOrders)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_FulfillmentOrder_Location");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "FulfillmentOrder";
        }

        public readonly struct Columns
        {
            public const string FulfillmentOrderId = "FulfillmentOrderId";
            public const string LocationId = "LocationId";
            public const string CustomerId = "CustomerId";
            public const string FulfillmentOrderType = "FulfillmentOrderType";
            public const string RequestDate = "RequestDate";
            public const string IsProcessed = "IsProcessed";
            public const string ProcessedDate = "ProcessedDate";
            public const string InvoiceNumber = "InvoiceNumber";
            public const string Name = "Name";
            public const string Attention = "Attention";
            public const string Address1 = "Address1";
            public const string Address2 = "Address2";
            public const string City = "City";
            public const string State = "State";
            public const string Zip = "Zip";
            public const string Phone = "Phone";
            public const string SpecialInstructions = "SpecialInstructions";
            public const string ShippingCarrier = "ShippingCarrier";
            public const string CustomCode = "CustomCode";
            public const string AddressBillingGroup = "AddressBillingGroup";
            public const string PurchaseOrder = "PurchaseOrder";
            public const string ShippingCost = "ShippingCost";
            public const string IsRenewal = "IsRenewal";
            public const string AddressGroupId = "AddressGroupId";
        }
        #endregion
    }
}
