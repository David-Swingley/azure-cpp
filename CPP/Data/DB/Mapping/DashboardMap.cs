using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class DashboardMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Dashboard>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Dashboard> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Dashboard", "dbo");

            // key
            builder.HasKey(t => t.DashboardId);

            // properties
            builder.Property(t => t.DashboardId)
                .IsRequired()
                .HasColumnName("DashboardId")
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

            builder.Property(t => t.ViewName)
                .IsRequired()
                .HasColumnName("ViewName")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            // relationships
            #endregion
        }

    }
}
