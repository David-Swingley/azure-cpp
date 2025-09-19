using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ReshipmentMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Reshipment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Reshipment> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Reshipment", "dbo");

            // key
            builder.HasKey(t => t.ReshipmentId);

            // properties
            builder.Property(t => t.ReshipmentId)
                .IsRequired()
                .HasColumnName("ReshipmentId")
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

            builder.Property(t => t.ShippingCost)
                .HasColumnName("ShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.OriginalShippedOrderId)
                .HasColumnName("OriginalShippedOrderId")
                .HasColumnType("bigint");

            builder.Property(t => t.RequestDate)
                .HasColumnName("RequestDate")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(getdate())");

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

            builder.Property(t => t.AddressGroupId)
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.AddressGroup)
                .WithMany(t => t.Reshipments)
                .HasForeignKey(d => d.AddressGroupId)
                .HasConstraintName("FK_Reshipment_AddressGroup");

            builder.HasOne(t => t.OriginalShippedOrder)
                .WithMany(t => t.OriginalReshipments)
                .HasForeignKey(d => d.OriginalShippedOrderId)
                .HasConstraintName("FK_Reshipment_ShippedOrder");

            builder.HasOne(t => t.Customer)
                .WithMany(t => t.Reshipments)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_ReshipmentOrder_Customer");

            builder.HasOne(t => t.Location)
                .WithMany(t => t.Reshipments)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_ReshipmentOrder_Location");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "Reshipment";
        }

        public readonly struct Columns
        {
            public const string ReshipmentId = "ReshipmentId";
            public const string LocationId = "LocationId";
            public const string CustomerId = "CustomerId";
            public const string Name = "Name";
            public const string Attention = "Attention";
            public const string Address1 = "Address1";
            public const string Address2 = "Address2";
            public const string City = "City";
            public const string State = "State";
            public const string Zip = "Zip";
            public const string SpecialInstructions = "SpecialInstructions";
            public const string IsShipped = "IsShipped";
            public const string ShippingCost = "ShippingCost";
            public const string OriginalShippedOrderId = "OriginalShippedOrderId";
            public const string RequestDate = "RequestDate";
            public const string ShippingCarrier = "ShippingCarrier";
            public const string CustomCode = "CustomCode";
            public const string AddressBillingGroup = "AddressBillingGroup";
            public const string PurchaseOrder = "PurchaseOrder";
            public const string AddressGroupId = "AddressGroupId";
        }
        #endregion
    }
}
