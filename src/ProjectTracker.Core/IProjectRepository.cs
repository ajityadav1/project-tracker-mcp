namespace ProjectTracker.Core;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> GetProjectsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Project>> GetProjectsWithTasksAsync(CancellationToken ct = default);
    Task<Project?> GetProjectWithTasksAsync(int projectId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectTask>> GetTasksByOwnerAsync(string owner, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectTask>> GetOverdueTasksAsync(DateOnly today, CancellationToken ct = default);
}