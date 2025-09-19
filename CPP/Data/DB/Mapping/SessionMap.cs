using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class SessionMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.Session>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.Session> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("Session", "dbo");

            // key
            builder.HasKey(t => t.SessionId);

            // properties
            builder.Property(t => t.SessionId)
                .IsRequired()
                .HasColumnName("SessionId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.SessionKey)
                .IsRequired()
                .HasColumnName("SessionKey")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(t => t.UserId)
                .IsRequired()
                .HasColumnName("UserId")
                .HasColumnType("bigint");

            builder.Property(t => t.Expires)
                .IsRequired()
                .HasColumnName("Expires")
                .HasColumnType("smalldatetime");

            // relationships
            #endregion
        }

    }
}
