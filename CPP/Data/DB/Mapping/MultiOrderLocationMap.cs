using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderLocationMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderLocation>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderLocation> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.Location", "dbo");

            // key
            builder.HasKey(t => t.LocationId);

            // properties
            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.OrderId)
                .IsRequired()
                .HasColumnName("OrderId")
                .HasColumnType("bigint");

            builder.Property(t => t.SubId)
                .HasColumnName("SubId")
                .HasColumnType("int");

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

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
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(t => t.Zip)
                .IsRequired()
                .HasColumnName("Zip")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.DateShipped)
                .HasColumnName("DateShipped")
                .HasColumnType("date");

            builder.Property(t => t.TrackingNumber)
                .HasColumnName("TrackingNumber")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.EmailSent)
                .IsRequired()
                .HasColumnName("EmailSent")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.ShippingCarrier)
                .HasColumnName("ShippingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.ShippingCost)
                .IsRequired()
                .HasColumnName("ShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.NeedsExport)
                .IsRequired()
                .HasColumnName("NeedsExport")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.AddressBillingGroup)
                .HasColumnName("AddressBillingGroup")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.OriginalLocationId)
                .HasColumnName("OriginalLocationId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.MultiOrderOrder)
                .WithMany(t => t.MultiOrderLocations)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_MultiOrder.Location_MultiOrder.Location");

            #endregion
        }

    }
}
