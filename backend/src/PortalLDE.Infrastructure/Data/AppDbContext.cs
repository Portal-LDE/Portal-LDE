using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalLDE.Infrastructure.Entities;

namespace PortalLDE.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUserEntity, IdentityRole<Guid>, Guid>

{
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options){}
    
    public DbSet<AuditLogEntity> AuditLogs { get; set; }
    public DbSet<ApplicationUserEntity> ApplicationUsers { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(builder);
        
    }
}