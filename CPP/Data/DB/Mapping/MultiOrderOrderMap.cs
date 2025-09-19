using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderOrderMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderOrder>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderOrder> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.Order", "dbo");

            // key
            builder.HasKey(t => t.OrderId);

            // properties
            builder.Property(t => t.OrderId)
                .IsRequired()
                .HasColumnName("OrderId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Email)
                .IsRequired()
                .HasColumnName("Email")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Phone)
                .IsRequired()
                .HasColumnName("Phone")
                .HasColumnType("varchar(30)")
                .HasMaxLength(30);

            builder.Property(t => t.QuoteNumber)
                .HasColumnName("QuoteNumber")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.InvoiceNumber)
                .HasColumnName("InvoiceNumber")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("tinyint");

            builder.Property(t => t.DateCreated)
                .IsRequired()
                .HasColumnName("DateCreated")
                .HasColumnType("smalldatetime")
                .HasDefaultValueSql("(getdate())");

            builder.Property(t => t.DateModified)
                .HasColumnName("DateModified")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.DateReadyToProcess)
                .HasColumnName("DateReadyToProcess")
                .HasColumnType("date");

            builder.Property(t => t.DateReadyToShip)
                .HasColumnName("DateReadyToShip")
                .HasColumnType("date");

            builder.Property(t => t.NetSuiteCustomerId)
                .HasColumnName("NetSuiteCustomerId")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.SpecialInstructions)
                .HasColumnName("SpecialInstructions")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.SalesRep)
                .HasColumnName("SalesRep")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.PurchaseOrder)
                .HasColumnName("PurchaseOrder")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.BillToEmailCC1)
                .HasColumnName("BillToEmailCC1")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.BillToEmailCC2)
                .HasColumnName("BillToEmailCC2")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.BillToEmailCC3)
                .HasColumnName("BillToEmailCC3")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.BillToEmailCC4)
                .HasColumnName("BillToEmailCC4")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.BillToEmailCC5)
                .HasColumnName("BillToEmailCC5")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.BillingTermId)
                .IsRequired()
                .HasColumnName("BillingTermId")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.CustomerType)
                .IsRequired()
                .HasColumnName("CustomerType")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.InvoiceFrequency)
                .IsRequired()
                .HasColumnName("InvoiceFrequency")
                .HasColumnType("tinyint")
                .HasDefaultValue(1);

            builder.Property(t => t.DateToShipLater)
                .HasColumnName("DateToShipLater")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.ConsolidatedByLocation)
                .IsRequired()
                .HasColumnName("ConsolidatedByLocation")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.OrderType)
                .IsRequired()
                .HasColumnName("OrderType")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.CustomerId)
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.ConsolidatedByAddressGroup)
                .IsRequired()
                .HasColumnName("ConsolidatedByAddressGroup")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.ConsolidatedByPurchaseOrder)
                .IsRequired()
                .HasColumnName("ConsolidatedByPurchaseOrder")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.InstallmentFrequency)
                .HasColumnName("InstallmentFrequency")
                .HasColumnType("int");

            builder.Property(t => t.ManualUpload)
                .IsRequired()
                .HasColumnName("ManualUpload")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.Memo)
                .HasColumnName("Memo")
                .HasColumnType("nvarchar(150)")
                .HasMaxLength(150);

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.MultiOrderOrders)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_MultiOrder.Order_Customer");

            #endregion
        }

    }
}
