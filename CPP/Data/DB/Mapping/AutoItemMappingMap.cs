using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class AutoItemMappingMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.AutoItemMapping>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.AutoItemMapping> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("AutoItem.Mapping", "dbo");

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
            builder.HasOne(t => t.AutoItem)
                .WithMany(t => t.AutoItemMappings)
                .HasForeignKey(d => d.AutoItemId)
                .HasConstraintName("FK_AutoItem.Mapping_AutoItem");

            builder.HasOne(t => t.Item)
                .WithMany(t => t.AutoItemMappings)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_AutoItem.Mapping_Item");

            #endregion
        }

    }
}
