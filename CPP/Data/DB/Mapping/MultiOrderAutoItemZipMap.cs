using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class MultiOrderAutoItemZipMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.MultiOrderAutoItemZip>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.MultiOrderAutoItemZip> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("MultiOrder.AutoItem.Zip", "dbo");

            // key
            builder.HasKey(t => t.AutoItemZipId);

            // properties
            builder.Property(t => t.AutoItemZipId)
                .IsRequired()
                .HasColumnName("AutoItemZipId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.AutoItemId)
                .IsRequired()
                .HasColumnName("AutoItemId")
                .HasColumnType("bigint");

            builder.Property(t => t.Zip)
                .IsRequired()
                .HasColumnName("Zip")
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            // relationships
            builder.HasOne(t => t.MultiOrderAutoItem)
                .WithMany(t => t.MultiOrderAutoItemZips)
                .HasForeignKey(d => d.AutoItemId)
                .HasConstraintName("FK_MultiOrder_AutoItem.Zip_AutoItem");

            #endregion
        }

    }
}
