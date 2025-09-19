using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class NetSuiteExportFileLogMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.NetSuiteExportFileLog>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.NetSuiteExportFileLog> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("NetSuiteExportFileLog", "dbo");

            // key
            builder.HasKey(t => t.FileName);

            // properties
            builder.Property(t => t.FileName)
                .IsRequired()
                .HasColumnName("FileName")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.LocationsCount)
                .IsRequired()
                .HasColumnName("LocationsCount")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.Created)
                .IsRequired()
                .HasColumnName("Created")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(getdate())");

            // relationships
            #endregion
        }

        #region Generated Constants
        public readonly struct Table
        {
            public const string Schema = "dbo";
            public const string Name = "NetSuiteExportFileLog";
        }

        public readonly struct Columns
        {
            public const string FileName = "FileName";
            public const string LocationsCount = "LocationsCount";
            public const string Created = "Created";
        }
        #endregion
    }
}
