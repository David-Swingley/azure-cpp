using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ShippedOrderMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ShippedOrder>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ShippedOrder> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ShippedOrder", "dbo");

            // key
            builder.HasKey(t => t.ShippedOrderId);

            // properties
            builder.Property(t => t.ShippedOrderId)
                .IsRequired()
                .HasColumnName("ShippedOrderId")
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

            builder.Property(t => t.InvoiceNumber)
                .HasColumnName("InvoiceNumber")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Name)
                .HasColumnName("Name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Attention)
                .HasColumnName("Attention")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address1)
                .HasColumnName("Address1")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address2)
                .HasColumnName("Address2")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.City)
                .HasColumnName("City")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.State)
                .HasColumnName("State")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Zip)
                .HasColumnName("Zip")
                .HasColumnType("nvarchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.Phone)
                .HasColumnName("Phone")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.DateProcessed)
                .HasColumnName("DateProcessed")
                .HasColumnType("date");

            builder.Property(t => t.TrackingNumber)
                .HasColumnName("TrackingNumber")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.DateShipped)
                .HasColumnName("DateShipped")
                .HasColumnType("date");

            builder.Property(t => t.DateCreated)
                .IsRequired()
                .HasColumnName("DateCreated")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.DateModified)
                .IsRequired()
                .HasColumnName("DateModified")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.ShipmentName)
                .HasColumnName("ShipmentName")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("tinyint")
                .HasDefaultValueSql("((1))");

            builder.Property(t => t.IsImported)
                .IsRequired()
                .HasColumnName("IsImported")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.IsReship)
                .HasColumnName("IsReship")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.NeedsExport)
                .IsRequired()
                .HasColumnName("NeedsExport")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.IsRenewal)
                .IsRequired()
                .HasColumnName("IsRenewal")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.ShippingCost)
                .HasColumnName("ShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.OriginalShippedOrderId)
                .HasColumnName("OriginalShippedOrderId")
                .HasColumnType("bigint");

            builder.Property(t => t.DoNotTrack)
                .HasColumnName("DoNotTrack")
                .HasColumnType("bit");

            builder.Property(t => t.TrackingId)
                .HasColumnName("TrackingId")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.TrackingUpdatedAt)
                .HasColumnName("TrackingUpdatedAt")
                .HasColumnType("datetime2");

            builder.Property(t => t.TrackingCarrier)
                .HasColumnName("TrackingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.TrackingStatus)
                .HasColumnName("TrackingStatus")
                .HasColumnType("int");

            builder.Property(t => t.TrackingDeliveryDate)
                .HasColumnName("TrackingDeliveryDate")
                .HasColumnType("datetime2");

            builder.Property(t => t.SpecialInstructions)
                .HasColumnName("SpecialInstructions")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.ComplianceCode)
                .HasColumnName("ComplianceCode")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.ShippingCarrier)
                .HasColumnName("ShippingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.OrderType)
                .HasColumnName("OrderType")
                .HasColumnType("int");
            
            builder.Property(t => t.IsInitial)
                .IsRequired()
                .HasColumnName("IsInitial")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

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

            builder.Property(t => t.AddressGroupId)
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.AddressGroup)
                .WithMany(t => t.ShippedOrders)
                .HasForeignKey(d => d.AddressGroupId)
                .HasConstraintName("FK_ShippedOrder_AddressGroup");

            builder.HasOne(t => t.Customer)
                .WithMany(t => t.ShippedOrders)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_ShippedOrder_Customer");

            builder.HasOne(t => t.Location)
                .WithMany(t => t.ShippedOrders)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_ShippedOrder_Location");

            #endregion
        }

    }
}
