using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderLocationItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderLocationItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderLocationItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.Location.Item", "dbo");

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

            builder.Property(t => t.Item)
                .IsRequired()
                .HasColumnName("Item")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Description)
                .IsRequired()
                .HasColumnName("Description")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Quantity)
                .IsRequired()
                .HasColumnName("Quantity")
                .HasColumnType("smallint");

            builder.Property(t => t.Price)
                .HasColumnName("Price")
                .HasColumnType("decimal(6,2)");

            // relationships
            builder.HasOne(t => t.MultiOrderLocation)
                .WithMany(t => t.MultiOrderLocationItems)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_MultiOrder.Location.Item_MultiOrder.Location");

            #endregion
        }

    }
}
