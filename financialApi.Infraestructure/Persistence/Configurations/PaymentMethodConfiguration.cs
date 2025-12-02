using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethodData>
{
    public void Configure(EntityTypeBuilder<PaymentMethodData> builder)
    {
        builder.ToTable("payment_method");
        builder.HasKey(pm => pm.PaymentMethodId);

        builder.Property(pm => pm.PaymentMethodId)
            .HasColumnName("payment_method_id")
            .ValueGeneratedNever();

        builder.Property(pm => pm.Code)
            .HasColumnName("code")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(pm => pm.Code)
            .IsUnique();

        builder.Property(pm => pm.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(pm => pm.Description)
            .HasColumnName("description")
            .HasMaxLength(500);
    }
}
