namespace ProjectTracker.Core;

// "WorkStatus", not "TaskStatus": that name clashes with System.Threading.Tasks.TaskStatus
public enum WorkStatus { NotStarted, InProgress, Blocked, Done }

public class Project
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Owner { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public List<ProjectTask> Tasks { get; set; } = [];
}

public class ProjectTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public required string Title { get; set; }
    public required string Owner { get; set; }
    public WorkStatus Status { get; set; }
    public DateOnly DueDate { get; set; }
}