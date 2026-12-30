namespace TaskTracker.Core.Models;

/// <summary>A task to fix something that is broken.</summary>
public class BugTask : WorkItem
{
    private const int PointsPerSeverityLevel = 10;

    public BugTask(int id, int projectId, string title, string assignee, DateOnly deadline,
        Priority priority, Severity severity)
        : base(id, projectId, title, assignee, deadline, priority)
    {
        Severity = Guard.DefinedOption(severity, "Severity");
    }

    /// <summary>How much damage the bug causes.</summary>
    public Severity Severity { get; private set; }

    /// <inheritdoc />
    /// <remarks>A bug adds points for severity, because worse damage needs a faster fix.</remarks>
    public override int CalculateUrgency(DateOnly today)
    {
        if (Status == WorkStatus.Done)
        {
            return 0;
        }

        return CalculateBaseUrgency(today) + (int)Severity * PointsPerSeverityLevel;
    }
}
