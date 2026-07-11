using Domain.Auditing;
using Domain.Auth;
using Domain.Permissions;
using Domain.Roles;
using Domain.Sessions;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core del módulo de administración de usuarios, roles y permisos.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<LoginThrottle> LoginThrottles => Set<LoginThrottle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(role =>
        {
            role.Property(r => r.Name).HasConversion<string>().HasMaxLength(20);
            role.HasIndex(r => r.Name).IsUnique();
        });

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email).IsRequired().HasMaxLength(320);
            user.HasIndex(u => u.Email).IsUnique();
            user.Property(u => u.PasswordHash).IsRequired();
            user.Property(u => u.Status).HasConversion<string>().HasMaxLength(20);
            user.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Permission>(permission =>
        {
            permission.Property(p => p.Role).HasConversion<string>().HasMaxLength(20);
            permission.Property(p => p.Resource).HasConversion<string>().HasMaxLength(20);
            permission.HasIndex(p => new { p.Role, p.Resource }).IsUnique();
        });

        modelBuilder.Entity<Session>(session =>
        {
            session.HasIndex(s => s.Token).IsUnique();
            session.HasIndex(s => s.UserId);
        });

        modelBuilder.Entity<AuditEntry>(audit =>
        {
            audit.Property(a => a.Action).IsRequired().HasMaxLength(40);
            audit.HasIndex(a => a.Action);
            audit.HasIndex(a => a.Timestamp);
        });

        modelBuilder.Entity<LoginThrottle>(throttle =>
        {
            throttle.Property(t => t.Key).IsRequired().HasMaxLength(320);
            throttle.HasIndex(t => t.Key).IsUnique();
        });
    }
}
