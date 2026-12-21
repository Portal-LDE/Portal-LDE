using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Entities;

public class AuditLogEntity
{
    public Guid Id { get; set; }
    public Guid? AuthorId { get; set; }                  // quem fez (null = system)
    public AuditAction Action { get; set; }              // enum
    public string EntityName { get; set; } = string.Empty; // e.g. "ApplicationUser"
    public string? EntityId { get; set; }                // id da entidade afetada
    public DateTime CreatedAt { get; set; }

    public ApplicationUserEntity? Author { get; set; }
}