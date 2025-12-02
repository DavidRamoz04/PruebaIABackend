using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class ChargeTypeConfiguration : IEntityTypeConfiguration<ChargeTypeData>
{
    public void Configure(EntityTypeBuilder<ChargeTypeData> builder)
    {
        builder.ToTable("charge_type");
        builder.HasKey(ct => ct.ChargeTypeId);

        builder.Property(ct => ct.ChargeTypeId)
            .HasColumnName("charge_type_id")
            .ValueGeneratedNever();

        builder.Property(ct => ct.Code)
            .HasColumnName("code")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(ct => ct.Code)
            .IsUnique();

        builder.Property(ct => ct.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(ct => ct.Description)
            .HasColumnName("description")
            .HasMaxLength(500);
    }
}
