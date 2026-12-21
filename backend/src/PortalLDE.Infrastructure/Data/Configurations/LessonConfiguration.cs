namespace PortalLDE.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalLDE.Infrastructure.Data.Entities;


public class LessonConfiguration : IEntityTypeConfiguration<LessonEntity>
{
    public void Configure(EntityTypeBuilder<LessonEntity> builder)
    {
        builder.ToTable("lessons");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.ModuleId)
            .IsRequired();

        builder.HasOne(l => l.Module)
            .WithMany(m => m.Lessons) 
            .HasForeignKey(l => l.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(l => l.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Description)
            .HasMaxLength(500);

        builder.Property(l => l.Content);

        builder.Property(l => l.VideoUrl)
            .HasMaxLength(2048);

        builder.Property(l => l.DurationMinutes);

        builder.Property(l => l.OrderIndex)
            .IsRequired();

        builder.HasIndex(l => new { l.ModuleId, l.OrderIndex });

        builder.Property(l => l.Status)
            .IsRequired()
            .HasConversion<string>() 
            .HasMaxLength(50);

        builder.Property(l => l.CreatedAt)
            .IsRequired();

        builder.Property(l => l.UpdatedAt)
            .IsRequired();

        builder.Property(l => l.PublishedAt);
    }
}