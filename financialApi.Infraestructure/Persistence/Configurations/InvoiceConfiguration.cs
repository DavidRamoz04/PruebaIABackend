using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<InvoiceData>
{
    public void Configure(EntityTypeBuilder<InvoiceData> builder)
    {
        builder.ToTable("invoice");
        builder.HasKey(i => i.InvoiceId);

        builder.Property(i => i.InvoiceId)
            .HasColumnName("invoice_id")
            .ValueGeneratedNever();

        builder.Property(i => i.ResidentId)
            .HasColumnName("resident_id")
            .IsRequired();

        builder.Property(i => i.InvoiceStatusId)
            .HasColumnName("invoice_status_id")
            .IsRequired();

        builder.Property(i => i.Prefix)
            .HasColumnName("prefix")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(i => i.InvoiceNumber)
            .HasColumnName("invoice_number")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(i => i.InvoiceCode)
            .HasColumnName("invoice_code")
            .HasMaxLength(40)
            .ValueGeneratedOnAddOrUpdate()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(i => i.InvoiceCode)
            .IsUnique();

        builder.HasIndex(i => new { i.Prefix, i.InvoiceNumber })
            .IsUnique();

        builder.Property(i => i.IssueDate)
            .HasColumnName("issue_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(i => i.DueDate)
            .HasColumnName("due_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(i => i.CutoffDate)
            .HasColumnName("cutoff_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(i => i.TotalAmount)
            .HasColumnName("total_amount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(i => i.Observation)
            .HasColumnName("observation")
            .HasMaxLength(500);

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(i => i.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(i => i.Resident)
            .WithMany(r => r.Invoices)
            .HasForeignKey(i => i.ResidentId);

        builder.HasOne(i => i.InvoiceStatus)
            .WithMany(s => s.Invoices)
            .HasForeignKey(i => i.InvoiceStatusId);

        builder.HasMany(i => i.Items)
            .WithOne(ii => ii.Invoice)
            .HasForeignKey(ii => ii.InvoiceId);

        builder.HasMany(i => i.Payments)
            .WithOne(p => p.Invoice)
            .HasForeignKey(p => p.InvoiceId);
    }
}
