using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLogData>
{
    public void Configure(EntityTypeBuilder<AuditLogData> builder)
    {
        builder.ToTable("audit_log");
        builder.HasKey(a => a.AuditId);

        builder.Property(a => a.AuditId)
            .HasColumnName("audit_id")
            .ValueGeneratedNever();

        builder.Property(a => a.TableName)
            .HasColumnName("table_name")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(a => a.RecordPk)
            .HasColumnName("record_pk")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(a => a.Operation)
            .HasColumnName("operation")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.ChangedAt)
            .HasColumnName("changed_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(a => a.ChangedByUserId)
            .HasColumnName("changed_by_user_id");

        builder.Property(a => a.OldRow)
            .HasColumnName("old_row")
            .HasColumnType("jsonb");

        builder.Property(a => a.NewRow)
            .HasColumnName("new_row")
            .HasColumnType("jsonb");

        builder.HasOne(a => a.ChangedByUser)
            .WithMany()
            .HasForeignKey(a => a.ChangedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
