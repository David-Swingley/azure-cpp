using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ShipmentMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Shipment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Shipment> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Shipment", "dbo");

            // key
            builder.HasKey(t => t.ShipmentId);

            // properties
            builder.Property(t => t.ShipmentId)
                .IsRequired()
                .HasColumnName("ShipmentId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.ItemGroupIDs)
                .HasColumnName("ItemGroupIDs")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.ItemIDs)
                .HasColumnName("ItemIDs")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.CreatedDate)
                .HasColumnName("CreatedDate")
                .HasColumnType("datetime");

            builder.Property(t => t.LastRunDate)
                .HasColumnName("LastRunDate")
                .HasColumnType("datetime");

            builder.Property(t => t.QtrState)
                .HasColumnName("QtrState")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.QtrMonth)
                .HasColumnName("QtrMonth")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.QtrYear)
                .HasColumnName("QtrYear")
                .HasColumnType("smallint");

            builder.Property(t => t.QtrReason)
                .HasColumnName("QtrReason")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.QtrDescription)
                .HasColumnName("QtrDescription")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.ShowOnHomepage)
                .IsRequired()
                .HasColumnName("ShowOnHomepage")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.EmailSent)
                .IsRequired()
                .HasColumnName("EmailSent")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.EmailTemplate)
                .HasColumnName("EmailTemplate")
                .HasColumnType("varchar(max)");

            builder.Property(t => t.EmailDate)
                .HasColumnName("EmailDate")
                .HasColumnType("datetime");

            builder.Property(t => t.EmailSentTo)
                .HasColumnName("EmailSentTo")
                .HasColumnType("nvarchar(max)");

            builder.Property(t => t.EmailSentToFailed)
                .HasColumnName("EmailSentToFailed")
                .HasColumnType("nvarchar(max)");

            builder.Property(t => t.EmailRequested)
                .IsRequired()
                .HasColumnName("EmailRequested")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.ComplianceCode)
                .HasColumnName("ComplianceCode")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            // relationships
            #endregion
        }

    }
}
