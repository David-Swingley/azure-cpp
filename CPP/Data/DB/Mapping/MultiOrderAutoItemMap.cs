using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderAutoItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderAutoItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderAutoItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.AutoItem", "dbo");

            // key
            builder.HasKey(t => t.AutoItemId);

            // properties
            builder.Property(t => t.AutoItemId)
                .IsRequired()
                .HasColumnName("AutoItemId")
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
                .HasColumnType("bit");

            builder.Property(t => t.State)
                .HasColumnName("State")
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            // relationships
            #endregion
        }

    }
}
