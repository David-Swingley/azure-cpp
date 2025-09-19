using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class ScheduledTaskMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.ScheduledTask>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.ScheduledTask> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("ScheduledTask", "dbo");

            // key
            builder.HasKey(t => t.ScheduledTaskId);

            // properties
            builder.Property(t => t.ScheduledTaskId)
                .IsRequired()
                .HasColumnName("ScheduledTaskId")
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

            builder.Property(t => t.Interval)
                .IsRequired()
                .HasColumnName("Interval")
                .HasColumnType("int");

            builder.Property(t => t.Active)
                .IsRequired()
                .HasColumnName("Active")
                .HasColumnType("bit");

            builder.Property(t => t.LastExecutionTimestamp)
                .HasColumnName("LastExecutionTimestamp")
                .HasColumnType("smalldatetime");

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("tinyint");

            builder.Property(t => t.APIMethod)
                .IsRequired()
                .HasColumnName("APIMethod")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100);

            builder.Property(t => t.LastErrorMessage)
                .HasColumnName("LastErrorMessage")
                .HasColumnType("varchar(1000)")
                .HasMaxLength(1000);

            builder.Property(t => t.InDev)
                .IsRequired()
                .HasColumnName("InDev")
                .HasColumnType("bit");

            // relationships
            #endregion
        }

    }
}
