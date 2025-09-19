using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MenuMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Menu>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Menu> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Menu", "dbo");

            // key
            builder.HasKey(t => t.MenuId);

            // properties
            builder.Property(t => t.MenuId)
                .IsRequired()
                .HasColumnName("MenuId")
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
