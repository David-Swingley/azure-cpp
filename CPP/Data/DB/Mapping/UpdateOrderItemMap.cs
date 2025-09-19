using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class UpdateOrderItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.UpdateOrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.UpdateOrderItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("UpdateOrder.Item", "dbo");

            // key
            builder.HasKey(t => t.UpdateOrderItemId);

            // properties
            builder.Property(t => t.UpdateOrderItemId)
                .IsRequired()
                .HasColumnName("UpdateOrderItemId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.UpdateOrderId)
                .IsRequired()
                .HasColumnName("UpdateOrderId")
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

            // relationships
            builder.HasOne(t => t.UpdateOrder)
                .WithMany(t => t.UpdateOrderItems)
                .HasForeignKey(d => d.UpdateOrderId)
                .HasConstraintName("FK_UpdateOrder.Item_UpdateOrder");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "UpdateOrder.Item";
        }

        public readonly struct Columns
        {
            public const string UpdateOrderItemId = "UpdateOrderItemId";
            public const string UpdateOrderId = "UpdateOrderId";
            public const string Item = "Item";
            public const string Quantity = "Quantity";
            public const string Description = "Description";
        }
        #endregion
    }
}
