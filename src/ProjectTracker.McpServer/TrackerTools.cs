using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using ProjectTracker.Core;

namespace ProjectTracker.McpServer;

// DTOs: never return EF entities from an API (Project <-> Task would loop forever in JSON)
public record ProjectDto(int Id, string Name, string Owner, DateOnly StartDate, DateOnly EndDate);
public record TaskDto(int Id, string Title, string Owner, string Status, DateOnly DueDate, string Project);

[McpServerToolType]
public class TrackerTools(IProjectRepository repo, TimeProvider time, ILogger<TrackerTools> logger)
{
    private DateOnly Today => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    private static TaskDto ToDto(ProjectTask t) =>
        new(t.Id, t.Title, t.Owner, t.Status.ToString(), t.DueDate, t.Project?.Name ?? "");

    [McpServerTool, Description("Lists all projects with id, owner and dates. Use this to find a project's id from its name.")]
    public async Task<IReadOnlyList<ProjectDto>> ListProjects(CancellationToken ct)
    {
        logger.LogInformation("Tool: list_projects");
        var projects = await repo.GetProjectsAsync(ct);
        return projects.Select(p => new ProjectDto(p.Id, p.Name, p.Owner, p.StartDate, p.EndDate)).ToList();
    }

    [McpServerTool, Description("Gets the red/amber/green health of ONE project, with task counts and the reasons. " +
                                "Call list_projects first if you only know the project name.")]
    public async Task<ProjectStatusReport> GetProjectStatus(
        [Description("The project's id")] int projectId, CancellationToken ct)
    {
        logger.LogInformation("Tool: get_project_status({ProjectId})", projectId);
        var project = await repo.GetProjectWithTasksAsync(projectId, ct)
            ?? throw new McpException($"No project with id {projectId}. Call list_projects to see valid ids.");
        return StatusRules.Evaluate(project, Today);
    }

    [McpServerTool, Description("Gets the red/amber/green health of ALL projects, worst first. " +
                                "Use for questions like 'which projects are at risk?'")]
    public async Task<IReadOnlyList<ProjectStatusReport>> GetPortfolioStatus(CancellationToken ct)
    {
        logger.LogInformation("Tool: get_portfolio_status");
        var projects = await repo.GetProjectsWithTasksAsync(ct);
        return projects.Select(p => StatusRules.Evaluate(p, Today))
                       .OrderByDescending(r => r.Health)
                       .ToList();
    }

    [McpServerTool, Description("Gets all tasks assigned to one person, across all projects, soonest due first.")]
    public async Task<IReadOnlyList<TaskDto>> GetTasksByOwner(
        [Description("The person's first name, e.g. 'Priya'")] string owner, CancellationToken ct)
    {
        logger.LogInformation("Tool: get_tasks_by_owner({Owner})", owner);
        var tasks = await repo.GetTasksByOwnerAsync(owner, ct);
        return tasks.Select(ToDto).ToList();
    }

    [McpServerTool, Description("Gets all tasks that are not done and past their due date, across all projects.")]
    public async Task<IReadOnlyList<TaskDto>> GetOverdueTasks(CancellationToken ct)
    {
        logger.LogInformation("Tool: get_overdue_tasks");
        var tasks = await repo.GetOverdueTasksAsync(Today, ct);
        return tasks.Select(ToDto).ToList();
    }
}