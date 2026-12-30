using TaskTracker.Core.Exceptions;

namespace TaskTracker.Core.Models;

/// <summary>
/// The data and rules shared by every kind of task.
/// It is abstract because a task must always be a specific kind, such as a bug or a feature.
/// </summary>
public abstract class WorkItem
{
    private const int PointsPerPriorityLevel = 10;
    private const int OverduePoints = 50;
    private const int DueVerySoonPoints = 30;
    private const int DueThisWeekPoints = 15;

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
    public WorkStatus Status { get; private set; }

    /// <summary>Scores how urgent the item is. Each kind of task has its own formula.</summary>
    /// <param name="today">The date to measure the deadline against.</param>
    /// <returns>A higher number for more urgent work, or 0 when the item is done.</returns>
    public abstract int CalculateUrgency(DateOnly today);

    /// <summary>Says whether the item is unfinished and its deadline has passed.</summary>
    /// <param name="today">The date to compare the deadline with.</param>
    public bool IsOverdue(DateOnly today)
    {
        // TODO (student): return true when Deadline is before today AND Status is not Done.
        throw new NotImplementedException("IsOverdue has not been written yet.");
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

    /// <summary>The part of the urgency score that all kinds of task share.</summary>
    protected int CalculateBaseUrgency(DateOnly today)
    {
        int priorityPoints = (int)Priority * PointsPerPriorityLevel;
        int daysLeft = Deadline.DayNumber - today.DayNumber;

        int deadlinePoints = daysLeft switch
        {
            < 0 => OverduePoints,
            <= 2 => DueVerySoonPoints,
            <= 7 => DueThisWeekPoints,
            _ => 0
        };

        return priorityPoints + deadlinePoints;
    }
}
