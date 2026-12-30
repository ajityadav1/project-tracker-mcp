using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core;

namespace ProjectTracker.Infrastructure;

public class TrackerDbContext(DbContextOptions<TrackerDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Project>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200);
            e.Property(p => p.Owner).HasMaxLength(100);
        });

        b.Entity<ProjectTask>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(300);
            e.Property(t => t.Owner).HasMaxLength(100);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20); // readable in SQL
            e.HasIndex(t => t.Owner);                                            // we query by owner
        });

        // Dummy seed data: no real people or company data
        b.Entity<Project>().HasData(
            new Project { Id = 1, Name = "Customer Portal Revamp", Owner = "Priya", StartDate = new(2026, 10, 1), EndDate = new(2027, 2, 28) },
            new Project { Id = 2, Name = "Data Platform Migration", Owner = "Rahul", StartDate = new(2026, 9, 15), EndDate = new(2027, 1, 31) },
            new Project { Id = 3, Name = "Mobile App v2", Owner = "Meera", StartDate = new(2026, 11, 1), EndDate = new(2027, 4, 30) });

        b.Entity<ProjectTask>().HasData(
            new ProjectTask { Id = 1, ProjectId = 1, Title = "Design login page", Owner = "Sana", Status = WorkStatus.Done, DueDate = new(2026, 11, 20) },
            new ProjectTask { Id = 2, ProjectId = 1, Title = "Integrate payment API", Owner = "Priya", Status = WorkStatus.InProgress, DueDate = new(2026, 11, 28) },
            new ProjectTask { Id = 3, ProjectId = 1, Title = "Accessibility review", Owner = "Kiran", Status = WorkStatus.NotStarted, DueDate = new(2026, 12, 5) },
            new ProjectTask { Id = 4, ProjectId = 1, Title = "Load testing", Owner = "Rahul", Status = WorkStatus.NotStarted, DueDate = new(2027, 1, 15) },
            new ProjectTask { Id = 5, ProjectId = 2, Title = "Schema mapping", Owner = "Rahul", Status = WorkStatus.Done, DueDate = new(2026, 10, 30) },
            new ProjectTask { Id = 6, ProjectId = 2, Title = "Migrate customer tables", Owner = "Kiran", Status = WorkStatus.Blocked, DueDate = new(2026, 11, 25) },
            new ProjectTask { Id = 7, ProjectId = 2, Title = "Reconciliation scripts", Owner = "Sana", Status = WorkStatus.InProgress, DueDate = new(2026, 12, 3) },
            new ProjectTask { Id = 8, ProjectId = 2, Title = "Cut-over plan", Owner = "Rahul", Status = WorkStatus.NotStarted, DueDate = new(2027, 1, 10) },
            new ProjectTask { Id = 9, ProjectId = 3, Title = "UX wireframes", Owner = "Meera", Status = WorkStatus.Done, DueDate = new(2026, 11, 15) },
            new ProjectTask { Id = 10, ProjectId = 3, Title = "Push notifications", Owner = "Priya", Status = WorkStatus.InProgress, DueDate = new(2027, 1, 20) },
            new ProjectTask { Id = 11, ProjectId = 3, Title = "Offline mode spike", Owner = "Sana", Status = WorkStatus.NotStarted, DueDate = new(2027, 2, 10) },
            new ProjectTask { Id = 12, ProjectId = 3, Title = "App store listing", Owner = "Meera", Status = WorkStatus.NotStarted, DueDate = new(2027, 3, 1) });
    }
}