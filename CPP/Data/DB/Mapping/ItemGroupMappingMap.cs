using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ItemGroupMappingMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ItemGroupMapping>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ItemGroupMapping> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ItemGroup.Mapping", "dbo");

            // key
            builder.HasKey(t => new { t.ItemId, t.ItemGroupId });

            // properties
            builder.Property(t => t.ItemId)
                .IsRequired()
                .HasColumnName("ItemId")
                .HasColumnType("bigint");

            builder.Property(t => t.ItemGroupId)
                .IsRequired()
                .HasColumnName("ItemGroupId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.ItemGroup)
                .WithMany(t => t.ItemGroupMappings)
                .HasForeignKey(d => d.ItemGroupId)
                .HasConstraintName("FK_Item_Group_Mappings_Item_Group");

            builder.HasOne(t => t.Item)
                .WithMany(t => t.ItemGroupMappings)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_Item_Group_Mappings_Items");

            #endregion
        }

    }
}
