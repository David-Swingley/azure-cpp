using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class LocationItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.LocationItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.LocationItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Location.Item", "dbo");

            // key
            builder.HasKey(t => t.LocationItemId);

            // properties
            builder.Property(t => t.LocationItemId)
                .IsRequired()
                .HasColumnName("LocationItemId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint");

            builder.Property(t => t.ItemId)
                .HasColumnName("ItemId")
                .HasColumnType("int");

            builder.Property(t => t.Item)
                .HasColumnName("Item")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Quantity)
                .IsRequired()
                .HasColumnName("Quantity")
                .HasColumnType("smallint");

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            // relationships
            builder.HasOne(t => t.Location)
                .WithMany(t => t.LocationItems)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Location.Item_Location");

            #endregion
        }

    }
}
