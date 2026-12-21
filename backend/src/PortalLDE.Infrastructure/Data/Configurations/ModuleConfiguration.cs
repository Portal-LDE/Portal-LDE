namespace PortalLDE.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalLDE.Infrastructure.Data.Entities;

public class ModuleConfiguration : IEntityTypeConfiguration<ModuleEntity>
{
    public void Configure(EntityTypeBuilder<ModuleEntity> builder)
    {
        builder.ToTable("modules");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.CourseId)
            .IsRequired();

        builder.HasOne(m => m.Course)
            .WithMany(c => c.Modules) // Ajuste se o nome da coleção em CourseEntity for diferente
            .HasForeignKey(m => m.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Description);

        builder.Property(m => m.OrderIndex)
            .IsRequired();

        builder.HasIndex(m => new { m.CourseId, m.OrderIndex });

        builder.Property(m => m.Status)
            .IsRequired()
            .HasConversion<string>() // Opcional: remova se preferir salvar como int
            .HasMaxLength(50);

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.Property(m => m.UpdatedAt)
            .IsRequired();

        builder.Property(m => m.PublishedAt);
    }
}