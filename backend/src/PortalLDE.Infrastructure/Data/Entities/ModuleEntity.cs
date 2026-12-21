using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Entities;

public class ModuleEntity
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public CourseEntity Course { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; }
    public PublicationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public ICollection<LessonEntity> Lessons { get; set; } = new List<LessonEntity>();
}