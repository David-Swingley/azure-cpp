using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ItemGroupMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ItemGroup>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ItemGroup> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ItemGroup", "dbo");

            // key
            builder.HasKey(t => t.ItemGroupId);

            // properties
            builder.Property(t => t.ItemGroupId)
                .IsRequired()
                .HasColumnName("ItemGroupId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Description)
                .IsRequired()
                .HasColumnName("Description")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Active)
                .IsRequired()
                .HasColumnName("Active")
                .HasColumnType("bit")
                .HasDefaultValueSql("((1))");

            // relationships
            #endregion
        }

    }
}
