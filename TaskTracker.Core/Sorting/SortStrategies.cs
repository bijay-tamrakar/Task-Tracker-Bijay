using TaskTracker.Core.Models;

namespace TaskTracker.Core.Sorting;

// Each strategy uses the ID to settle a tie, so the final order is always the same.

/// <summary>Lowest ID first. Binary search needs this order.</summary>
public class IdSort : ISortStrategy
{
    public string Name => "ID";

    public int Compare(WorkItem? first, WorkItem? second)
    {
        return first!.Id.CompareTo(second!.Id);
    }
}

/// <summary>Earliest deadline first.</summary>
public class DeadlineSort : ISortStrategy
{
    public string Name => "deadline";

    public int Compare(WorkItem? first, WorkItem? second)
    {
        int result = first!.Deadline.CompareTo(second!.Deadline);
        return result != 0 ? result : first.Id.CompareTo(second.Id);
    }
}

/// <summary>Highest priority first.</summary>
public class PrioritySort : ISortStrategy
{
    public string Name => "priority";

    public int Compare(WorkItem? first, WorkItem? second)
    {
        // Second is compared with first, which reverses the order to highest first.
        int result = second!.Priority.CompareTo(first!.Priority);
        return result != 0 ? result : first.Id.CompareTo(second.Id);
    }
}

/// <summary>Highest urgency score first.</summary>
public class UrgencySort : ISortStrategy
{
    private readonly DateOnly _today;

    public UrgencySort(DateOnly today)
    {
        _today = today;
    }

    public string Name => "urgency";

    public int Compare(WorkItem? first, WorkItem? second)
    {
        int result = second!.CalculateUrgency(_today).CompareTo(first!.CalculateUrgency(_today));
        return result != 0 ? result : first.Id.CompareTo(second.Id);
    }
}
