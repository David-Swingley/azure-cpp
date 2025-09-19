using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.DB.Mapping
{
    public partial class EmailLogMap
        : IEntityTypeConfiguration<CPP.Data.DB.Entities.EmailLog>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CPP.Data.DB.Entities.EmailLog> builder)
        {
            #region Generated Configure
            // table
            builder.ToTable("EmailLog", "dbo");

            // key
            builder.HasKey(t => t.EmailLogId);

            // properties
            builder.Property(t => t.EmailLogId)
                .IsRequired()
                .HasColumnName("EmailLogId")
                .HasColumnType("bigint")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Subject)
                .HasColumnName("Subject")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Body)
                .HasColumnName("Body")
                .HasColumnType("nvarchar(max)");

            builder.Property(t => t.Type)
                .IsRequired()
                .HasColumnName("Type")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("Status")
                .HasColumnType("int")
                .HasDefaultValue(0);

            builder.Property(t => t.Sender)
                .HasColumnName("Sender")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255);

            builder.Property(t => t.Recipient)
                .IsRequired()
                .HasColumnName("Recipient")
                .HasColumnType("nvarchar(512)")
                .HasMaxLength(512);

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
            public const string Name = "EmailLog";
        }

        public readonly struct Columns
        {
            public const string EmailLogId = "EmailLogId";
            public const string Subject = "Subject";
            public const string Body = "Body";
            public const string Type = "Type";
            public const string Status = "Status";
            public const string Sender = "Sender";
            public const string Recipient = "Recipient";
            public const string Created = "Created";
        }
        #endregion
    }
}
