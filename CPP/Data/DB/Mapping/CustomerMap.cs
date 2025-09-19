using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class CustomerMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Customer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Customer> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Customer", "dbo");

            // key
            builder.HasKey(t => t.CustomerId);

            // properties
            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Memo)
                .HasColumnName("Memo")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.DefaultShippingCarrier)
                .IsRequired()
                .HasColumnName("DefaultShippingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Active)
                .IsRequired()
                .HasColumnName("Active")
                .HasColumnType("bit");

            builder.Property(t => t.DateCreated)
                .IsRequired()
                .HasColumnName("DateCreated")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.DateModified)
                .IsRequired()
                .HasColumnName("DateModified")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.EmailRenewals)
                .IsRequired()
                .HasColumnName("EmailRenewals")
                .HasColumnType("bit")
                .HasDefaultValue(true);

            builder.Property(t => t.IsProRated)
                .IsRequired()
                .HasColumnName("IsProRated")
                .HasColumnType("bit")
                .HasDefaultValue(true);

            builder.Property(t => t.IntranetKey)
                .HasColumnName("IntranetKey")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.EmailTracking)
                .IsRequired()
                .HasColumnName("EmailTracking")
                .HasColumnType("bit")
                .HasDefaultValue(true);

            builder.Property(t => t.RequireReplacementApproval)
                .HasColumnName("RequireReplacementApproval")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.DefaultPlanYear)
                .HasColumnName("DefaultPlanYear")
                .HasColumnType("tinyint");

            builder.Property(t => t.Notes)
                .HasColumnName("Notes")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.UseAutoAddons)
                .HasColumnName("UseAutoAddons")
                .HasColumnType("bit")
                .HasDefaultValueSql("((1))");

            builder.Property(t => t.TelecommuteStates)
                .HasColumnName("TelecommuteStates")
                .HasColumnType("varchar(250)")
                .HasMaxLength(250);

            builder.Property(t => t.TelecommuteStatesSpanish)
                .HasColumnName("TelecommuteStatesSpanish")
                .HasColumnType("varchar(500)")
                .HasMaxLength(500);

            builder.Property(t => t.TelecommuteRenewalDate)
                .HasColumnName("TelecommuteRenewalDate")
                .HasColumnType("date");

            builder.Property(t => t.DateInactive)
                .HasColumnName("DateInactive")
                .HasColumnType("date");

            builder.Property(t => t.EmployeePDFEmail)
                .HasColumnName("EmployeePDFEmail")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.IsDistributor)
                .HasColumnName("IsDistributor")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.TelecommuteProvinces)
                .HasColumnName("TelecommuteProvinces")
                .HasColumnType("varchar(250)")
                .HasMaxLength(250);

            builder.Property(t => t.TelecommuteProvincesFrench)
                .HasColumnName("TelecommuteProvincesFrench")
                .HasColumnType("varchar(500)")
                .HasMaxLength(500);

            builder.Property(t => t.SalesRep)
                .HasColumnName("SalesRep")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.EmailShipments)
                .IsRequired()
                .HasColumnName("EmailShipments")
                .HasColumnType("bit")
                .HasDefaultValue(true);

            builder.Property(t => t.ManualUpload)
                .IsRequired()
                .HasColumnName("ManualUpload")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.SubscriptionEndDate)
                .HasColumnName("SubscriptionEndDate")
                .HasColumnType("date");

            builder.Property(t => t.BillingTermId)
                .IsRequired()
                .HasColumnName("BillingTermId")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.BillToEmail)
                .HasColumnName("BillToEmail")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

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

            builder.Property(t => t.InstallmentFrequency)
                .HasColumnName("InstallmentFrequency")
                .HasColumnType("int");

            builder.Property(t => t.InvoiceFrequency)
                .HasColumnName("InvoiceFrequency")
                .HasColumnType("tinyint");

            builder.Property(t => t.ConsolidatedByLocation)
                .IsRequired()
                .HasColumnName("ConsolidatedByLocation")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.ConsolidatedByAddressGroup)
                .IsRequired()
                .HasColumnName("ConsolidatedByAddressGroup")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.ConsolidatedByPurchaseOrder)
                .IsRequired()
                .HasColumnName("ConsolidatedByPurchaseOrder")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.CustomerType)
                .IsRequired()
                .HasColumnName("CustomerType")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.OutsolveId)
                .HasColumnName("OutsolveId")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.BlanketPurchaseOrder)
                .HasColumnName("BlanketPurchaseOrder")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.TelecommuteRenewalYears)
                .IsRequired()
                .HasColumnName("TelecommuteRenewalYears")
                .HasColumnType("int")
                .HasDefaultValue(1);

            builder.Property(t => t.SystemOrigin)
                .IsRequired()
                .HasColumnName("SystemOrigin")
                .HasColumnType("int")
                .HasDefaultValue(0);

            // relationships
            #endregion
        }

    }
}
