using System.Text.Json.Serialization;
using TaskTracker.Core.Exceptions;

namespace TaskTracker.Core.Models;

/// <summary>
/// The data and rules shared by every kind of task.
/// It is abstract because a task must always be a specific kind, such as a bug or a feature.
/// </summary>
/// <remarks>The JsonDerivedType lines store the kind in the file, so loading rebuilds the right class.</remarks>
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class WorkItem : IEntity
{
    /// <summary>A deadline this many days away, or fewer, counts as due soon.</summary>
    public const int DueSoonDays = 7;

    private const int PointsPerPriorityLevel = 10;
    private const int OverduePoints = 50;
    private const int DueVerySoonPoints = 30;
    private const int DueThisWeekPoints = 15;

    private List<int> _blockerIds = [];

    protected WorkItem(int id, int projectId, string title, string assignee, DateOnly deadline, Priority priority)
    {
        Id = Guard.PositiveId(id, "Task ID");
        ProjectId = Guard.PositiveId(projectId, "Project ID");
        Title = Guard.RequiredText(title, "Title");
        Assignee = Guard.RequiredText(assignee, "Assignee");
        Deadline = deadline;
        Priority = Guard.DefinedOption(priority, "Priority");
        Status = WorkStatus.ToDo;
    }

    /// <summary>The unique number of this item. It never changes.</summary>
    public int Id { get; }

    /// <summary>The project this item belongs to.</summary>
    public int ProjectId { get; }

    public string Title { get; private set; }

    public string Assignee { get; private set; }

    public DateOnly Deadline { get; private set; }

    public Priority Priority { get; private set; }

    /// <summary>The current stage. Only <see cref="ChangeStatus"/> can change it.</summary>
    /// <remarks>JsonInclude lets the JSON loader use the private setter.</remarks>
    [JsonInclude]
    public WorkStatus Status { get; private set; }

    /// <summary>The IDs of the tasks that must be done before this one can start.</summary>
    [JsonInclude]
    public IReadOnlyList<int> BlockerIds
    {
        get => _blockerIds.AsReadOnly();
        private set => _blockerIds = value?.ToList() ?? [];
    }

    /// <summary>Scores how urgent the item is. Each kind of task has its own formula.</summary>
    /// <param name="today">The date to measure the deadline against.</param>
    /// <returns>A higher number for more urgent work, or 0 when the item is done.</returns>
    public abstract int CalculateUrgency(DateOnly today);

    /// <summary>Says whether the item is unfinished and its deadline has passed.</summary>
    /// <param name="today">The date to compare the deadline with.</param>
    public bool IsOverdue(DateOnly today)
    {
        return Deadline < today && Status != WorkStatus.Done;
    }

    /// <summary>Says whether the item is unfinished and due between today and seven days from now.</summary>
    /// <param name="today">The date to compare the deadline with.</param>
    public bool IsDueSoon(DateOnly today)
    {
        int daysLeft = Deadline.DayNumber - today.DayNumber;
        return daysLeft >= 0 && daysLeft <= DueSoonDays && Status != WorkStatus.Done;
    }

    /// <summary>Replaces the details that every kind of task has.</summary>
    public void UpdateDetails(string title, string assignee, DateOnly deadline, Priority priority)
    {
        // Check everything first, so a bad value cannot leave the item half changed.
        string newTitle = Guard.RequiredText(title, "Title");
        string newAssignee = Guard.RequiredText(assignee, "Assignee");
        Priority newPriority = Guard.DefinedOption(priority, "Priority");

        Title = newTitle;
        Assignee = newAssignee;
        Deadline = deadline;
        Priority = newPriority;
    }

    /// <summary>Says whether the item is allowed to move to the given status.</summary>
    public bool CanChangeStatusTo(WorkStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (WorkStatus.ToDo, WorkStatus.InProgress) => true,
            (WorkStatus.InProgress, WorkStatus.InReview) => true,
            (WorkStatus.InReview, WorkStatus.InProgress) => true, // sent back for more work
            (WorkStatus.InReview, WorkStatus.Done) => true,
            (WorkStatus.Done, WorkStatus.InProgress) => true,     // reopened
            _ => false
        };
    }

    /// <summary>Moves the item to a new status.</summary>
    /// <exception cref="InvalidStatusChangeException">The move is not allowed.</exception>
    public void ChangeStatus(WorkStatus newStatus)
    {
        if (!CanChangeStatusTo(newStatus))
        {
            throw new InvalidStatusChangeException(Status, newStatus);
        }

        Status = newStatus;
    }

    /// <summary>Records that another task must be done before this one.</summary>
    public void AddBlocker(int blockerId)
    {
        if (_blockerIds.Contains(blockerId))
        {
            throw new ValidationException($"Task {blockerId} already blocks task {Id}.");
        }

        _blockerIds.Add(blockerId);
    }

    /// <summary>Removes a link made by <see cref="AddBlocker"/>.</summary>
    public void RemoveBlocker(int blockerId)
    {
        if (!_blockerIds.Remove(blockerId))
        {
            throw new ValidationException($"Task {blockerId} does not block task {Id}.");
        }
    }

    /// <summary>Makes an independent copy, so a change can be prepared without touching the original.</summary>
    public WorkItem Clone()
    {
        WorkItem copy = (WorkItem)MemberwiseClone();
        copy._blockerIds = [.. _blockerIds]; // otherwise both objects would share one list
        return copy;
    }

    /// <summary>The part of the urgency score that all kinds of task share.</summary>
    protected int CalculateBaseUrgency(DateOnly today)
    {
        int priorityPoints = (int)Priority * PointsPerPriorityLevel;
        int daysLeft = Deadline.DayNumber - today.DayNumber;

        int deadlinePoints = daysLeft switch
        {
            < 0 => OverduePoints,
            <= 2 => DueVerySoonPoints,
            <= DueSoonDays => DueThisWeekPoints,
            _ => 0
        };

        return priorityPoints + deadlinePoints;
    }
}
