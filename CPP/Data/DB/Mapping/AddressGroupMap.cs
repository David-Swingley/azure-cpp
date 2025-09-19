using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class AddressGroupMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.AddressGroup>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.AddressGroup> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("AddressGroup", "dbo");

            // key
            builder.HasKey(t => t.AddressGroupId);

            // properties
            builder.Property(t => t.AddressGroupId)
                .IsRequired()
                .HasColumnName("AddressGroupId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("bigint");

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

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
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.AddressGroups)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_AddressGroup_Customer");

            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "AddressGroup";
        }

        public readonly struct Columns
        {
            public const string AddressGroupId = "AddressGroupId";
            public const string CustomerId = "CustomerId";
            public const string Name = "Name";
            public const string BillToEmail = "BillToEmail";
            public const string BillToEmailCC1 = "BillToEmailCC1";
            public const string BillToEmailCC2 = "BillToEmailCC2";
            public const string BillToEmailCC3 = "BillToEmailCC3";
            public const string BillToEmailCC4 = "BillToEmailCC4";
            public const string BillToEmailCC5 = "BillToEmailCC5";
        }
        #endregion
    }
}
