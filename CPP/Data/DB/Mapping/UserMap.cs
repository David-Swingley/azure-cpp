using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class UserMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.User> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("User", "dbo");

            // key
            builder.HasKey(t => t.UserId);

            // properties
            builder.Property(t => t.UserId)
                .IsRequired()
                .HasColumnName("UserId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.UserName)
                .IsRequired()
                .HasColumnName("UserName")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Hash)
                .IsRequired()
                .HasColumnName("Hash")
                .HasColumnType("char(84)")
                .HasMaxLength(84);

            builder.Property(t => t.FirstName)
                .IsRequired()
                .HasColumnName("FirstName")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.LastName)
                .IsRequired()
                .HasColumnName("LastName")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Email)
                .IsRequired()
                .HasColumnName("Email")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.LoginAttempts)
                .IsRequired()
                .HasColumnName("LoginAttempts")
                .HasColumnType("smallint");

            builder.Property(t => t.MustChangePassword)
                .IsRequired()
                .HasColumnName("MustChangePassword")
                .HasColumnType("bit");

            builder.Property(t => t.Active)
                .IsRequired()
                .HasColumnName("Active")
                .HasColumnType("bit");

            builder.Property(t => t.Nonce)
                .HasColumnName("Nonce")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.RoleId)
                .IsRequired()
                .HasColumnName("RoleId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.Role)
                .WithMany(t => t.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_User_Role");

            #endregion
        }

    }
}
