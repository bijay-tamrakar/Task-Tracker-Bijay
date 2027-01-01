using TaskTracker.Core.Models;

namespace TaskTracker.Core.Services;

/// <summary>Factory pattern: the one place that creates new tasks and gives them unique IDs.</summary>
public class WorkItemFactory
{
    private readonly IdGenerator _ids;

    public WorkItemFactory(IdGenerator ids)
    {
        _ids = ids;
    }

    public BugTask CreateBug(int projectId, string title, string assignee, DateOnly deadline,
        Priority priority, Severity severity)
    {
        return new BugTask(_ids.Next(), projectId, title, assignee, deadline, priority, severity);
    }

    public FeatureTask CreateFeature(int projectId, string title, string assignee, DateOnly deadline,
        Priority priority, int effortPoints)
    {
        return new FeatureTask(_ids.Next(), projectId, title, assignee, deadline, priority, effortPoints);
    }

    /// <summary>Marks an ID loaded from a file as used.</summary>
    public void MarkUsed(int id)
    {
        _ids.MarkUsed(id);
    }
}
