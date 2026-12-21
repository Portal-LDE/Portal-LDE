using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Entities;

public class CourseEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int WorkloadHours { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? CoverAltText { get; set; }

    public Guid CategoryId { get; set; }
    public CategoryEntity Category { get; set; } = null!;

    public PublicationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public ICollection<ModuleEntity> Modules { get; set; } = new List<ModuleEntity>();
}