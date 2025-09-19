using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class LocationMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Location>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Location> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Location", "dbo");

            // key
            builder.HasKey(t => t.LocationId);

            // properties
            builder.Property(t => t.LocationId)
                .IsRequired()
                .HasColumnName("LocationId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.StartDate)
                .HasColumnName("StartDate")
                .HasColumnType("date");

            builder.Property(t => t.EndDate)
                .HasColumnName("EndDate")
                .HasColumnType("date");

            builder.Property(t => t.InvoiceNumber)
                .HasColumnName("InvoiceNumber")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(t => t.PlanYear)
                .HasColumnName("PlanYear")
                .HasColumnType("tinyint");

            builder.Property(t => t.Name)
                .HasColumnName("Name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(t => t.Attention)
                .HasColumnName("Attention")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address1)
                .HasColumnName("Address1")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.Address2)
                .HasColumnName("Address2")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.City)
                .HasColumnName("City")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.State)
                .HasColumnName("State")
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(t => t.Zip)
                .HasColumnName("Zip")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.Phone)
                .HasColumnName("Phone")
                .HasColumnType("varchar(105)")
                .HasMaxLength(105);

            builder.Property(t => t.DateCreated)
                .IsRequired()
                .HasColumnName("DateCreated")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.DateModifed)
                .IsRequired()
                .HasColumnName("DateModifed")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("tinyint");

            builder.Property(t => t.SpecialInstructions)
                .HasColumnName("SpecialInstructions")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.AddressUpdateDate)
                .HasColumnName("AddressUpdateDate")
                .HasColumnType("date");

            builder.Property(t => t.ShippingCarrier)
                .HasColumnName("ShippingCarrier")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.IsBadAddress)
                .IsRequired()
                .HasColumnName("IsBadAddress")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.IsRenewalRequested)
                .IsRequired()
                .HasColumnName("IsRenewalRequested")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.DateToShip)
                .HasColumnName("DateToShip")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.IsImported)
                .IsRequired()
                .HasColumnName("IsImported")
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(t => t.HasInitialAddress)
                .HasColumnName("HasInitialAddress")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.IsOnHold)
                .HasColumnName("IsOnHold")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.NeedsExport)
                .HasColumnName("NeedsExport")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.IsRenewal)
                .HasColumnName("IsRenewal")
                .HasColumnType("bit")
                .HasDefaultValueSql("((0))");

            builder.Property(t => t.OriginalSubscriptionDate)
                .HasColumnName("OriginalSubscriptionDate")
                .HasColumnType("date");

            builder.Property(t => t.CustomCode)
                .HasColumnName("CustomCode")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(t => t.InactiveDate)
                .HasColumnName("InactiveDate")
                .HasColumnType("date");

            builder.Property(t => t.AddressBillingGroup)
                .HasColumnName("AddressBillingGroup")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.PurchaseOrder)
                .HasColumnName("PurchaseOrder")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.LocationType)
                .IsRequired()
                .HasColumnName("LocationType")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.ShippingCost)
                .HasColumnName("ShippingCost")
                .HasColumnType("decimal(6,2)");
            
            builder.Property(t => t.ShippingCostFulfillment)
                .HasColumnName("ShippingCostFulfillment")
                .HasColumnType("decimal(6,2)");

            builder.Property(t => t.ShippingCarrierFulfillment)
                .HasColumnName("ShippingCarrierFulfillment")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);
            
            builder.Property(t => t.AddressGroupId)
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint");

            builder.Property(t => t.QRCodeEmail)
                .HasColumnName("QRCodeEmail")
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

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

            // relationships
            builder.HasOne(t => t.AddressGroup)
                .WithMany(t => t.Locations)
                .HasForeignKey(d => d.AddressGroupId)
                .HasConstraintName("FK_Location_AddressGroup");

            builder.HasOne(t => t.Customer)
                .WithMany(t => t.Locations)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Order_Customer");

            #endregion
        }

    }
}
