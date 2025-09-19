using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class TaxRateMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.TaxRate>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.TaxRate> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("TaxRate", "dbo");

            // key
            builder.HasKey(t => t.TaxRateId);

            // properties
            builder.Property(t => t.TaxRateId)
                .IsRequired()
                .HasColumnName("TaxRateId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.State)
                .IsRequired()
                .HasColumnName("State")
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(t => t.ZipCode)
                .HasColumnName("ZipCode")
                .HasColumnType("varchar(5)")
                .HasMaxLength(5);

            builder.Property(t => t.Rate)
                .IsRequired()
                .HasColumnName("Rate")
                .HasColumnType("decimal(6,5)");

            // relationships
            #endregion
        }

    }
}
