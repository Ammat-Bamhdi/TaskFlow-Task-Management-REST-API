using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Models.Entities;

namespace TaskFlow.Data;

/// <summary>
/// Application database context with Identity support
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // User -> Projects (One-to-Many)
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Projects)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Project -> Tasks (One-to-Many)
        builder.Entity<Project>()
            .HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.Entity<Project>()
            .HasIndex(p => p.UserId);

        builder.Entity<TaskItem>()
            .HasIndex(t => t.ProjectId);

        builder.Entity<TaskItem>()
            .HasIndex(t => t.Status);

        builder.Entity<TaskItem>()
            .HasIndex(t => t.Priority);

        builder.Entity<TaskItem>()
            .HasIndex(t => t.Deadline);
    }
}

