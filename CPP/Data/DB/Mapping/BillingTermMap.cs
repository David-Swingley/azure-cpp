using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class BillingTermMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.BillingTerm>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.BillingTerm> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("BillingTerm", "dbo");

            // key
            builder.HasKey(t => t.BillingTermId);

            // properties
            builder.Property(t => t.BillingTermId)
                .IsRequired()
                .HasColumnName("BillingTermId")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Key)
                .IsRequired()
                .HasColumnName("Key")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.Order)
                .IsRequired()
                .HasColumnName("Order")
                .HasColumnType("int")
                .HasDefaultValue(0);

            // relationships
            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "BillingTerm";
        }

        public readonly struct Columns
        {
            public const string BillingTermId = "BillingTermId";
            public const string Name = "Name";
            public const string Key = "Key";
            public const string Order = "Order";
        }
        #endregion
    }
}
