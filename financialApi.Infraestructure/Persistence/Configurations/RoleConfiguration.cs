using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace financialApi.Infraestructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<RoleData>
{
    public void Configure(EntityTypeBuilder<RoleData> builder)
    {
        builder.ToTable("role");
        builder.HasKey(r => r.RoleId);

        builder.Property(r => r.RoleId)
            .HasColumnName("role_id")
            .ValueGeneratedNever();

        builder.Property(r => r.Code)
            .HasColumnName("code")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(r => r.Code)
            .IsUnique();

        builder.Property(r => r.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();
    }
}
