using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ReshipmentItemMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ReshipmentItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ReshipmentItem> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Reshipment.Item", "dbo");

            // key
            builder.HasKey(t => t.ReshipmentItemId);

            // properties
            builder.Property(t => t.ReshipmentItemId)
                .IsRequired()
                .HasColumnName("ReshipmentItemId")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.ReshipmentId)
                .IsRequired()
                .HasColumnName("ReshipmentId")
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
            builder.HasOne(t => t.Reshipment)
                .WithMany(t => t.ReshipmentItems)
                .HasForeignKey(d => d.ReshipmentId)
                .HasConstraintName("FK_Reshipment.Item_Reshipment");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "Reshipment.Item";
        }

        public readonly struct Columns
        {
            public const string ReshipmentItemId = "ReshipmentItemId";
            public const string ReshipmentId = "ReshipmentId";
            public const string Item = "Item";
            public const string Quantity = "Quantity";
            public const string Description = "Description";
        }
        #endregion
    }
}
