using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class LocationInitialAddressMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.LocationInitialAddress>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.LocationInitialAddress> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Location.InitialAddress", "dbo");

            // key
            builder.HasKey(t => t.LocationInitialAddressId);

            // properties
            builder.Property(t => t.LocationInitialAddressId)
                .IsRequired()
                .HasColumnName("LocationInitialAddressId")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint");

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
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(t => t.Zip)
                .HasColumnName("Zip")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            // relationships
            builder.HasOne(t => t.Location)
                .WithMany(t => t.LocationInitialAddresses)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_LocationInitialAddress_Location");

            #endregion
        }

    }
}
