using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class InvoiceStatusConfiguration : IEntityTypeConfiguration<InvoiceStatusData>
{
    public void Configure(EntityTypeBuilder<InvoiceStatusData> builder)
    {
        builder.ToTable("invoice_status");
        builder.HasKey(s => s.InvoiceStatusId);

        builder.Property(s => s.InvoiceStatusId)
            .HasColumnName("invoice_status_id")
            .ValueGeneratedNever();

        builder.Property(s => s.Code)
            .HasColumnName("code")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(s => s.Code)
            .IsUnique();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();
    }
}
