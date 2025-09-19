using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class EmployeePDFShipmentMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.EmployeePDFShipment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.EmployeePDFShipment> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("EmployeePDFShipment", "dbo");

            // key
            builder.HasKey(t => t.EmployeePDFShipmentId);

            // properties
            builder.Property(t => t.EmployeePDFShipmentId)
                .IsRequired()
                .HasColumnName("EmployeePDFShipmentId")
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

            builder.Property(t => t.CreatedDate)
                .HasColumnName("CreatedDate")
                .HasColumnType("datetime");

            builder.Property(t => t.State)
                .IsRequired()
                .HasColumnName("State")
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(t => t.EmailSent)
                .IsRequired()
                .HasColumnName("EmailSent")
                .HasColumnType("bit");

            builder.Property(t => t.EmailTemplate)
                .HasColumnName("EmailTemplate")
                .HasColumnType("varchar(8000)")
                .HasMaxLength(8000);

            // relationships
            #endregion
        }

    }
}
