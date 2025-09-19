using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class FulfillmentOrderItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.FulfillmentOrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.FulfillmentOrderItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("FulfillmentOrder.Item", "dbo");

            // key
            builder.HasKey(t => t.FulfillmentOrderItemId);

            // properties
            builder.Property(t => t.FulfillmentOrderItemId)
                .IsRequired()
                .HasColumnName("FulfillmentOrderItemId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.FulfillmentOrderId)
                .IsRequired()
                .HasColumnName("FulfillmentOrderId")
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
            builder.HasOne(t => t.FulfillmentOrder)
                .WithMany(t => t.FulfillmentOrderItems)
                .HasForeignKey(d => d.FulfillmentOrderId)
                .HasConstraintName("FK_FulfillmentOrder.Item_FulfillmentOrder");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "FulfillmentOrder.Item";
        }

        public readonly struct Columns
        {
            public const string FulfillmentOrderItemId = "FulfillmentOrderItemId";
            public const string FulfillmentOrderId = "FulfillmentOrderId";
            public const string Item = "Item";
            public const string Quantity = "Quantity";
            public const string Description = "Description";
        }
        #endregion
    }
}
