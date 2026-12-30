using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core;

namespace ProjectTracker.Infrastructure;

public class ProjectRepository(TrackerDbContext db) : IProjectRepository
{
    public async Task<IReadOnlyList<Project>> GetProjectsAsync(CancellationToken ct = default) =>
        await db.Projects.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Project>> GetProjectsWithTasksAsync(CancellationToken ct = default) =>
        await db.Projects.AsNoTracking().Include(p => p.Tasks).OrderBy(p => p.Id).ToListAsync(ct);

    public Task<Project?> GetProjectWithTasksAsync(int projectId, CancellationToken ct = default) =>
        db.Projects.AsNoTracking().Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == projectId, ct);

    // SQL Server's default collation is case-insensitive, so "priya" matches "Priya"
    public async Task<IReadOnlyList<ProjectTask>> GetTasksByOwnerAsync(string owner, CancellationToken ct = default) =>
        await db.Tasks.AsNoTracking().Include(t => t.Project)
            .Where(t => t.Owner == owner)
            .OrderBy(t => t.DueDate)
            .ToListAsync(ct);

    // Filtered in SQL for efficiency; same rule as StatusRules.IsOverdue
    public async Task<IReadOnlyList<ProjectTask>> GetOverdueTasksAsync(DateOnly today, CancellationToken ct = default) =>
        await db.Tasks.AsNoTracking().Include(t => t.Project)
            .Where(t => t.Status != WorkStatus.Done && t.DueDate < today)
            .OrderBy(t => t.DueDate)
            .ToListAsync(ct);
}