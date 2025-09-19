using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class CustomerEmployeePDFMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.CustomerEmployeePDF>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.CustomerEmployeePDF> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Customer.EmployeePDF", "dbo");

            // key
            builder.HasKey(t => t.EmployeePDFId);

            // properties
            builder.Property(t => t.EmployeePDFId)
                .IsRequired()
                .HasColumnName("EmployeePDFId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.Name)
                .HasColumnName("Name")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Email)
                .IsRequired()
                .HasColumnName("Email")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.PDFStates)
                .HasColumnName("PDFStates")
                .HasColumnType("varchar(250)")
                .HasMaxLength(250);

            builder.Property(t => t.PDFStatesSpanish)
                .HasColumnName("PDFStatesSpanish")
                .HasColumnType("varchar(500)")
                .HasMaxLength(500);

            builder.Property(t => t.RenewalDate)
                .HasColumnName("RenewalDate")
                .HasColumnType("date");

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.CustomerEmployeePDFs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Customer.Employee_Customer");

            #endregion
        }

    }
}
