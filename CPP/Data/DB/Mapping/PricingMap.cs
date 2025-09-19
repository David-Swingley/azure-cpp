using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class PricingMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Pricing>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Pricing> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Pricing", "dbo");

            // key
            builder.HasKey(t => t.PricingId);

            // properties
            builder.Property(t => t.PricingId)
                .IsRequired()
                .HasColumnName("PricingId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.Fed1yr)
                .IsRequired()
                .HasColumnName("FED1YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp501yr)
                .IsRequired()
                .HasColumnName("CPP501YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp601yr)
                .IsRequired()
                .HasColumnName("CPP601YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Fed2yr)
                .IsRequired()
                .HasColumnName("FED2YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp502yr)
                .IsRequired()
                .HasColumnName("CPP502YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp602yr)
                .IsRequired()
                .HasColumnName("CPP602YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Fed3yr)
                .IsRequired()
                .HasColumnName("FED3YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp503yr)
                .IsRequired()
                .HasColumnName("CPP503YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp603yr)
                .IsRequired()
                .HasColumnName("CPP603YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.NewOrderShippingCost)
                .IsRequired()
                .HasColumnName("NewOrderShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.ReplacementShippingCost)
                .IsRequired()
                .HasColumnName("ReplacementShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Preorder)
                .IsRequired()
                .HasColumnName("Preorder")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.PreOrderShippingCost)
                .IsRequired()
                .HasColumnName("PreOrderShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp801yr)
                .IsRequired()
                .HasColumnName("CPP801YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp802yr)
                .IsRequired()
                .HasColumnName("CPP802YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.Cpp803yr)
                .IsRequired()
                .HasColumnName("CPP803YR")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.CanadianShippingCost)
                .IsRequired()
                .HasColumnName("CanadianShippingCost")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.EComplianceSingle)
                .IsRequired()
                .HasColumnName("EComplianceSingle")
                .HasColumnType("decimal(6,2)")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.EComplianceAllUS)
                .IsRequired()
                .HasColumnName("EComplianceAllUS")
                .HasColumnType("decimal(6,2)")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.EComplianceAllCA)
                .IsRequired()
                .HasColumnName("EComplianceAllCA")
                .HasColumnType("decimal(6,2)")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.Replacement50)
                .IsRequired()
                .HasColumnName("Replacement50")
                .HasColumnType("decimal(6,2)")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.CanadianRevisionCost)
                .IsRequired()
                .HasColumnName("CanadianRevisionCost")
                .HasColumnType("decimal(6,2)")
                .HasDefaultValueSql("((0))");

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.Pricings)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Pricing_Customer");

            #endregion
        }

    }
}
