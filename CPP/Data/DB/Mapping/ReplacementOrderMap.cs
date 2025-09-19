using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ReplacementOrderMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ReplacementOrder>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ReplacementOrder> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ReplacementOrder", "dbo");

            // key
            builder.HasKey(t => t.ReplacementOrderId);

            // properties
            builder.Property(t => t.ReplacementOrderId)
                .IsRequired()
                .HasColumnName("ReplacementOrderId")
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

            builder.Property(t => t.RequestDate)
                .IsRequired()
                .HasColumnName("RequestDate")
                .HasColumnType("datetime");

            builder.Property(t => t.InvoiceNumber)
                .HasColumnName("InvoiceNumber")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Attention)
                .HasColumnName("Attention")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address1)
                .IsRequired()
                .HasColumnName("Address1")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address2)
                .HasColumnName("Address2")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.City)
                .IsRequired()
                .HasColumnName("City")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.State)
                .IsRequired()
                .HasColumnName("State")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Zip)
                .IsRequired()
                .HasColumnName("Zip")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.SpecialInstructions)
                .HasColumnName("SpecialInstructions")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.IsShipped)
                .IsRequired()
                .HasColumnName("IsShipped")
                .HasColumnType("bit");

            builder.Property(t => t.ShippedDate)
                .HasColumnName("ShippedDate")
                .HasColumnType("datetime");

            builder.Property(t => t.TrackingNumber)
                .HasColumnName("TrackingNumber")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Phone)
                .HasColumnName("Phone")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.DoNotBill)
                .HasColumnName("DoNotBill")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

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

            builder.Property(t => t.AddressGroupId)
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.AddressGroup)
                .WithMany(t => t.ReplacementOrders)
                .HasForeignKey(d => d.AddressGroupId)
                .HasConstraintName("FK_ReplacementOrder_AddressGroup");

            builder.HasOne(t => t.Customer)
                .WithMany(t => t.ReplacementOrders)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_ReplacementOrder_Customer");

            builder.HasOne(t => t.Location)
                .WithMany(t => t.ReplacementOrders)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_ReplacementOrder_Location");

            #endregion
        }

    }
}
