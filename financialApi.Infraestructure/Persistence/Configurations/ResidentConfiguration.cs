using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class ResidentConfiguration : IEntityTypeConfiguration<ResidentData>
{
    public void Configure(EntityTypeBuilder<ResidentData> builder)
    {
        builder.ToTable("resident");
        builder.HasKey(r => r.ResidentId);

        builder.Property(r => r.ResidentId)
            .HasColumnName("resident_id")
            .ValueGeneratedNever();

        builder.Property(r => r.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(r => r.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.DocumentNumber)
            .HasColumnName("document_number")
            .HasMaxLength(50);

        builder.Property(r => r.ApartmentCode)
            .HasColumnName("apartment_code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.Phone)
            .HasColumnName("phone")
            .HasMaxLength(30);

        builder.Property(r => r.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.HasIndex(r => r.ApartmentCode)
            .IsUnique();

        builder.HasOne(r => r.User)
            .WithOne(u => u.Resident)
            .HasForeignKey<ResidentData>(r => r.UserId);

        builder.HasMany(r => r.Invoices)
            .WithOne(i => i.Resident)
            .HasForeignKey(i => i.ResidentId);
    }
}
