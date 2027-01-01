namespace TaskTracker.Core.Models;

/// <summary>A task to fix something that is broken.</summary>
public class BugTask : WorkItem
{
    private const int PointsPerSeverityLevel = 10;

    public BugTask(int id, int projectId, string title, string assignee, DateOnly deadline,
        Priority priority, Severity severity)
        : base(id, projectId, title, assignee, deadline, priority)
    {
        ChangeSeverity(severity);
    }

    /// <summary>How much damage the bug causes.</summary>
    public Severity Severity { get; private set; }

    /// <summary>Sets a new severity after checking it is a real option.</summary>
    public void ChangeSeverity(Severity severity)
    {
        Severity = Guard.DefinedOption(severity, "Severity");
    }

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
