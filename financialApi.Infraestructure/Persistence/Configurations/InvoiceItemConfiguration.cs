using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItemData>
{
    public void Configure(EntityTypeBuilder<InvoiceItemData> builder)
    {
        builder.ToTable("invoice_item");
        builder.HasKey(ii => ii.InvoiceItemId);

        builder.Property(ii => ii.InvoiceItemId)
            .HasColumnName("invoice_item_id")
            .ValueGeneratedNever();

        builder.Property(ii => ii.InvoiceId)
            .HasColumnName("invoice_id")
            .IsRequired();

        builder.Property(ii => ii.ChargeTypeId)
            .HasColumnName("charge_type_id")
            .IsRequired();

        builder.Property(ii => ii.Description)
            .HasColumnName("description")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(ii => ii.Quantity)
            .HasColumnName("quantity")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(ii => ii.UnitAmount)
            .HasColumnName("unit_amount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(ii => ii.TotalAmount)
            .HasColumnName("total_amount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.HasOne(ii => ii.Invoice)
            .WithMany(i => i.Items)
            .HasForeignKey(ii => ii.InvoiceId);

        builder.HasOne(ii => ii.ChargeType)
            .WithMany(ct => ct.InvoiceItems)
            .HasForeignKey(ii => ii.ChargeTypeId);
    }
}
