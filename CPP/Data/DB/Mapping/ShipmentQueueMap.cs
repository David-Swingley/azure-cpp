using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ShipmentQueueMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ShipmentQueue>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ShipmentQueue> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ShipmentQueue", "dbo");

            // key
            builder.HasKey(t => t.ShipmentQueueId);

            // properties
            builder.Property(t => t.ShipmentQueueId)
                .IsRequired()
                .HasColumnName("ShipmentQueueId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint");

            builder.Property(t => t.ShipmentId)
                .IsRequired()
                .HasColumnName("ShipmentId")
                .HasColumnType("bigint");

            builder.Property(t => t.IsVerified)
                .IsRequired()
                .HasColumnName("IsVerified")
                .HasColumnType("bit");

            builder.Property(t => t.Item)
                .IsRequired()
                .HasColumnName("Item")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Quantity)
                .IsRequired()
                .HasColumnName("Quantity")
                .HasColumnType("int");

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            // relationships
            builder.HasOne(t => t.Location)
                .WithMany(t => t.ShipmentQueues)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_ShipmentQueue_Location");

            builder.HasOne(t => t.Shipment)
                .WithMany(t => t.ShipmentQueues)
                .HasForeignKey(d => d.ShipmentId)
                .HasConstraintName("FK_ShipmentQueue_Shipment");

            #endregion
        }

    }
}
