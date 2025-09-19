using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Item>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Item> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Item", "dbo");

            // key
            builder.HasKey(t => t.ItemId);

            // properties
            builder.Property(t => t.ItemId)
                .IsRequired()
                .HasColumnName("ItemId")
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

            builder.Property(t => t.DefaultPrice)
                .HasColumnName("DefaultPrice")
                .HasColumnType("decimal(5,2)");

            builder.Property(t => t.FriendlyDescription)
                .HasColumnName("FriendlyDescription")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            // relationships
            #endregion
        }

    }
}
