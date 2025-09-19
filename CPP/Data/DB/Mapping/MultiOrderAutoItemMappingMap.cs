using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderAutoItemMappingMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderAutoItemMapping>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderAutoItemMapping> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.AutoItem.Mapping", "dbo");

            // key
            builder.HasKey(t => new { t.ItemId, t.AutoItemId });

            // properties
            builder.Property(t => t.ItemId)
                .IsRequired()
                .HasColumnName("ItemId")
                .HasColumnType("bigint");

            builder.Property(t => t.AutoItemId)
                .IsRequired()
                .HasColumnName("AutoItemId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.MultiOrderAutoItem)
                .WithMany(t => t.MultiOrderAutoItemMappings)
                .HasForeignKey(d => d.AutoItemId)
                .HasConstraintName("FK_MultiOrder_AutoItem.Mapping_AutoItem");

            builder.HasOne(t => t.MultiOrderItem)
                .WithMany(t => t.MultiOrderAutoItemMappings)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_MultiOrder_AutoItem.Mapping_Item");

            #endregion
        }

    }
}
