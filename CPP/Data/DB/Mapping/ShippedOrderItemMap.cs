using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ShippedOrderItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ShippedOrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ShippedOrderItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ShippedOrder.Item", "dbo");

            // key
            builder.HasKey(t => t.ShippedOrderItemId);

            // properties
            builder.Property(t => t.ShippedOrderItemId)
                .IsRequired()
                .HasColumnName("ShippedOrderItemId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.ShippedOrderId)
                .IsRequired()
                .HasColumnName("ShippedOrderId")
                .HasColumnType("bigint");

            builder.Property(t => t.ItemId)
                .HasColumnName("ItemId")
                .HasColumnType("int");

            builder.Property(t => t.Item)
                .HasColumnName("Item")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Quantity)
                .IsRequired()
                .HasColumnName("Quantity")
                .HasColumnType("smallint");

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Price)
                .HasColumnName("Price")
                .HasColumnType("decimal(6,2)");

            // relationships
            builder.HasOne(t => t.ShippedOrder)
                .WithMany(t => t.ShippedOrderItems)
                .HasForeignKey(d => d.ShippedOrderId)
                .HasConstraintName("FK_ShippedOrder.Item_ShippedOrder");

            #endregion
        }

    }
}
