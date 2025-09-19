using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class PricingHistoryMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.PricingHistory>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.PricingHistory> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("PricingHistory", "dbo");

            // key
            builder.HasKey(t => t.PricingHistoryId);

            // properties
            builder.Property(t => t.PricingHistoryId)
                .IsRequired()
                .HasColumnName("PricingHistoryId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");
            
            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30);
            
            builder.Property(t => t.OldPrice)
                .IsRequired()
                .HasColumnName("OldPrice")
                .HasColumnType("decimal(6,2)");
            
            builder.Property(t => t.NewPrice)
                .IsRequired()
                .HasColumnName("NewPrice")
                .HasColumnType("decimal(6,2)");
            
            builder.Property(t => t.DateChanged)
                .IsRequired()
                .HasColumnName("DateChanged")
                .HasColumnType("datetime");

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.PricingHistories)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_PricingHistory_Customer");

            #endregion
        }

    }
}
