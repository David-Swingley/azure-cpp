using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class SystemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.System>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.System> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("System", "dbo");

            // key
            builder.HasKey(t => t.SystemId);

            // properties
            builder.Property(t => t.SystemId)
                .IsRequired()
                .HasColumnName("SystemId")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.QuoteNumber)
                .IsRequired()
                .HasColumnName("QuoteNumber")
                .HasColumnType("bigint");

            builder.Property(t => t.InvoiceNumber)
                .IsRequired()
                .HasColumnName("InvoiceNumber")
                .HasColumnType("bigint");

            // relationships
            #endregion
        }

    }
}
