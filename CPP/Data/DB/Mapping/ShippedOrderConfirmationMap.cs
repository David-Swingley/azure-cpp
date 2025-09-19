using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ShippedOrderConfirmationMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ShippedOrderConfirmation>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ShippedOrderConfirmation> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ShippedOrder.Confirmation", "dbo");

            // key
            builder.HasKey(t => t.ShippedOrderId);

            // properties
            builder.Property(t => t.ShippedOrderId)
                .IsRequired()
                .HasColumnName("ShippedOrderId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.ConfirmationId)
                .IsRequired()
                .HasColumnName("ConfirmationId")
                .HasColumnType("uniqueidentifier")
                .HasDefaultValueSql("(newid())");

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("int")
                .HasDefaultValue(0);

            // relationships
            builder.HasOne(t => t.ShippedOrder)
                .WithOne(t => t.ShippedOrderConfirmation)
                .HasForeignKey<CPP.Data.DB.Entities.ShippedOrderConfirmation>(d => d.ShippedOrderId)
                .HasConstraintName("FK_ShippedOrder.Confirmation_ShippedOrder");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "ShippedOrder.Confirmation";
        }

        public readonly struct Columns
        {
            public const string ShippedOrderId = "ShippedOrderId";
            public const string ConfirmationId = "ConfirmationId";
            public const string Status = "Status";
        }
        #endregion
    }
}
