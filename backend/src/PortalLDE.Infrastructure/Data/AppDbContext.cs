using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalLDE.Infrastructure.Data.Entities;

namespace PortalLDE.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUserEntity, IdentityRole<Guid>, Guid>

{
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options){}
    
    public DbSet<CategoryEntity> Category { get; set; }
    public DbSet<ModuleEntity> Module { get; set; }
    public DbSet<LessonEntity> Lessons { get; set; }
    public DbSet<CourseEntity> Courses { get; set; }
    public DbSet<AuditLogEntity> AuditLogs { get; set; }
    public DbSet<ApplicationUserEntity> ApplicationUsers { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(builder);
        
    }
}