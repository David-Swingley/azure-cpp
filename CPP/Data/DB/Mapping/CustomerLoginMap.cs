using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class CustomerLoginMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.CustomerLogin>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.CustomerLogin> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Customer.Login", "dbo");

            // key
            builder.HasKey(t => t.LoginId);

            // properties
            builder.Property(t => t.LoginId)
                .IsRequired()
                .HasColumnName("LoginId")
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

            builder.Property(t => t.Hash)
                .IsRequired()
                .HasColumnName("Hash")
                .HasColumnType("char(84)")
                .HasMaxLength(84);

            builder.Property(t => t.SendNotifications)
                .IsRequired()
                .HasColumnName("SendNotifications")
                .HasColumnType("bit");

            builder.Property(t => t.LoginType)
                .IsRequired()
                .HasColumnName("LoginType")
                .HasColumnType("tinyint");

            builder.Property(t => t.OldPassword)
                .HasColumnName("OldPassword")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            // relationships
            builder.HasOne(t => t.Customer)
                .WithMany(t => t.CustomerLogins)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Customer.Login_Customer");

            #endregion
        }

    }
}
