using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class NotificationHistoryMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.NotificationHistory>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.NotificationHistory> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("NotificationHistory", "dbo");

            // key
            builder.HasKey(t => t.NotificationHistoryId);

            // properties
            builder.Property(t => t.NotificationHistoryId)
                .IsRequired()
                .HasColumnName("NotificationHistoryId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint");

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.DateSent)
                .IsRequired()
                .HasColumnName("DateSent")
                .HasColumnType("date");

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.NotificationHistories)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_NotificationHistory_Customer");

            builder.HasOne(t => t.Location)
                .WithMany(t => t.NotificationHistories)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_NotificationHistory_Location");

            #endregion
        }

    }
}
