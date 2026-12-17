using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalLDE.Domain.Entities;
using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.Cpf)
            .HasColumnName("cpf")
            .HasMaxLength(11);

        builder.HasIndex(u => u.Cpf)
            .IsUnique()
            .HasFilter("\"cpf\" IS NOT NULL");

        builder.Property(u => u.PhoneNumber)
            .HasColumnName("telefone")
            .HasMaxLength(20);

        builder.Property(u => u.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(UserStatus.Ativo);

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");
    }
}