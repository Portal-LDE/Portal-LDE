using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Entities;

public class LessonEntity
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public ModuleEntity Module { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Content { get; set; }
    public string? VideoUrl { get; set; }
    public int? DurationMinutes { get; set; }

    public int OrderIndex { get; set; }
    public PublicationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}
