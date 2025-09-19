using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class PricingItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.PricingItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.PricingItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Pricing.Item", "dbo");

            // key
            builder.HasKey(t => t.PricingItemId);

            // properties
            builder.Property(t => t.PricingItemId)
                .IsRequired()
                .HasColumnName("PricingItemId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Price)
                .IsRequired()
                .HasColumnName("Price")
                .HasColumnType("decimal(6,2)");

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.PricingItems)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Pricing.Item_Customer");

            #endregion
        }

    }
}
