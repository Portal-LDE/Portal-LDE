using Microsoft.AspNetCore.Identity;
using PortalLDE.Domain.Enums;

namespace PortalLDE.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? Cpf { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Ativo;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}