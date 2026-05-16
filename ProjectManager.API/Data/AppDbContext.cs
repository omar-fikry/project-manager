using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Models;

namespace ProjectManager.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<AppTask> Tasks => Set<AppTask>();
    public DbSet<Milestone> Milestones => Set<Milestone>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<ResourceBooking> ResourceBookings => Set<ResourceBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<AppTask>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Task)
            .WithMany(t => t.Assignments)
            .HasForeignKey(a => a.TaskId);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Member)
            .WithMany(m => m.AssignedTasks)
            .HasForeignKey(a => a.TeamMemberId);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Resource)
            .WithMany()  // Resource doesn't need a collection of assignments, we use ResourceBooking
            .HasForeignKey(a => a.ResourceId);
    }
}