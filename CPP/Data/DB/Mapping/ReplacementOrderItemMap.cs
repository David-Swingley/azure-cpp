using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ReplacementOrderItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ReplacementOrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ReplacementOrderItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ReplacementOrder.Item", "dbo");

            // key
            builder.HasKey(t => t.ReplacementOrderItemId);

            // properties
            builder.Property(t => t.ReplacementOrderItemId)
                .IsRequired()
                .HasColumnName("ReplacementOrderItemId")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.ReplacementOrderId)
                .IsRequired()
                .HasColumnName("ReplacementOrderId")
                .HasColumnType("bigint");

            builder.Property(t => t.Item)
                .IsRequired()
                .HasColumnName("Item")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Quantity)
                .IsRequired()
                .HasColumnName("Quantity")
                .HasColumnType("int");

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Price)
                .HasColumnName("Price")
                .HasColumnType("decimal(6,2)");

            // relationships
            builder.HasOne(t => t.ReplacementOrder)
                .WithMany(t => t.ReplacementOrderItems)
                .HasForeignKey(d => d.ReplacementOrderId)
                .HasConstraintName("FK_ReplacementOrder.Item_ReplacementOrder");

            #endregion
        }

    }
}
