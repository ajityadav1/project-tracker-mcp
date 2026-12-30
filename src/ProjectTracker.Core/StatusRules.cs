using System.Text.Json.Serialization;

namespace ProjectTracker.Core;

[JsonConverter(typeof(JsonStringEnumConverter<Health>))]   // "Red" in JSON, not 2
public enum Health { Green, Amber, Red }

public record ProjectStatusReport(
    int ProjectId,
    string ProjectName,
    string Owner,
    Health Health,
    int TotalTasks,
    int DoneTasks,
    int OverdueTasks,
    int BlockedTasks,
    int PercentComplete,
    IReadOnlyList<string> Reasons);

public static class StatusRules
{
    public const int RedOverdueThreshold = 3;

    public static bool IsOverdue(ProjectTask t, DateOnly today) =>
        t.Status != WorkStatus.Done && t.DueDate < today;

    // Rules (simple and explainable):
    //  Red   = any blocked task, or 3+ overdue tasks
    //  Amber = 1-2 overdue tasks
    //  Green = nothing blocked or overdue
    public static ProjectStatusReport Evaluate(Project project, DateOnly today)
    {
        var tasks = project.Tasks;
        var overdue = tasks.Where(t => IsOverdue(t, today)).ToList();
        var blocked = tasks.Where(t => t.Status == WorkStatus.Blocked).ToList();
        int done = tasks.Count(t => t.Status == WorkStatus.Done);
        int percent = tasks.Count == 0 ? 0 : (int)Math.Round(100.0 * done / tasks.Count);

        Health health =
            blocked.Count > 0 || overdue.Count >= RedOverdueThreshold ? Health.Red :
            overdue.Count > 0 ? Health.Amber :
            Health.Green;

        var reasons = new List<string>();
        foreach (var t in blocked)
            reasons.Add($"Task {t.Id} '{t.Title}' is blocked (owner: {t.Owner}).");
        foreach (var t in overdue)
            reasons.Add($"Task {t.Id} '{t.Title}' is {today.DayNumber - t.DueDate.DayNumber} days overdue (owner: {t.Owner}).");
        reasons.Insert(0, health switch
        {
            Health.Red when blocked.Count > 0 => "RED because at least one task is blocked.",
            Health.Red => $"RED because {overdue.Count} tasks are overdue (threshold: {RedOverdueThreshold}).",
            Health.Amber => $"AMBER because {overdue.Count} task(s) are overdue.",
            _ => "GREEN because no tasks are blocked or overdue."
        });

        return new ProjectStatusReport(project.Id, project.Name, project.Owner, health,
            tasks.Count, done, overdue.Count, blocked.Count, percent, reasons);
    }
}