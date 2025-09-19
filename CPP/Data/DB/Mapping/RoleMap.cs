using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class RoleMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Role>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Role> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Role", "dbo");

            // key
            builder.HasKey(t => t.RoleId);

            // properties
            builder.Property(t => t.RoleId)
                .IsRequired()
                .HasColumnName("RoleId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.Description)
                .HasColumnName("Description")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.DashboardId)
                .IsRequired()
                .HasColumnName("DashboardId")
                .HasColumnType("bigint");

            builder.Property(t => t.MenuId)
                .IsRequired()
                .HasColumnName("MenuId")
                .HasColumnType("bigint");

            // relationships
            builder.HasOne(t => t.Dashboard)
                .WithMany(t => t.Roles)
                .HasForeignKey(d => d.DashboardId)
                .HasConstraintName("FK_Role_Dashboard");

            builder.HasOne(t => t.Menu)
                .WithMany(t => t.Roles)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK_Role_Menu");

            #endregion
        }

    }
}
