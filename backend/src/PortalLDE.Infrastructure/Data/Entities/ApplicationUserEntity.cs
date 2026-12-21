using Microsoft.AspNetCore.Identity;
using PortalLDE.Domain.Enums;

namespace PortalLDE.Infrastructure.Data.Entities;

public class ApplicationUserEntity : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime? LastLoginAt { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}