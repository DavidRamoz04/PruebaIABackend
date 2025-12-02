using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentData>
{
    public void Configure(EntityTypeBuilder<PaymentData> builder)
    {
        builder.ToTable("payment");
        builder.HasKey(p => p.PaymentId);

        builder.Property(p => p.PaymentId)
            .HasColumnName("payment_id")
            .ValueGeneratedNever();

        builder.Property(p => p.InvoiceId)
            .HasColumnName("invoice_id")
            .IsRequired();

        builder.Property(p => p.PaymentDate)
            .HasColumnName("payment_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasColumnName("amount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(p => p.IsAbono)
            .HasColumnName("is_abono")
            .IsRequired();

        builder.Property(p => p.PaymentMethodId)
            .HasColumnName("payment_method_id");

        builder.Property(p => p.Reference)
            .HasColumnName("reference")
            .HasMaxLength(100);

        builder.Property(p => p.CreatedByUserId)
            .HasColumnName("created_by_user_id");

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(p => p.Invoice)
            .WithMany(i => i.Payments)
            .HasForeignKey(p => p.InvoiceId);

        builder.HasOne(p => p.PaymentMethod)
            .WithMany(pm => pm.Payments)
            .HasForeignKey(p => p.PaymentMethodId);

        builder.HasOne(p => p.CreatedByUser)
            .WithMany(u => u.PaymentsCreated)
            .HasForeignKey(p => p.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
