using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ReturnMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Return>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Return> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Return", "dbo");

            // key
            builder.HasKey(t => t.ReturnsId);

            // properties
            builder.Property(t => t.ReturnsId)
                .IsRequired()
                .HasColumnName("ReturnsId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.OrderNumber)
                .IsRequired()
                .HasColumnName("OrderNumber")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.System)
                .IsRequired()
                .HasColumnName("System")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.StatusDate)
                .IsRequired()
                .HasColumnName("StatusDate")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.Email)
                .IsRequired()
                .HasColumnName("Email")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.TrackingNumber)
                .IsRequired()
                .HasColumnName("TrackingNumber")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Company)
                .HasColumnName("Company")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Attention)
                .HasColumnName("Attention")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Address1)
                .HasColumnName("Address1")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Address2)
                .HasColumnName("Address2")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.City)
                .HasColumnName("City")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.State)
                .HasColumnName("State")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Zip)
                .HasColumnName("Zip")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Status)
                .HasColumnName("Status")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.IsProcessed)
                .IsRequired()
                .HasColumnName("IsProcessed")
                .HasColumnType("bit");

            // relationships
            #endregion
        }

    }
}
