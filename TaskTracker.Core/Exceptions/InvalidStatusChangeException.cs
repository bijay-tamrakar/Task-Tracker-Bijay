using TaskTracker.Core.Models;

namespace TaskTracker.Core.Exceptions;

/// <summary>Raised when a work item is asked to make a status move that is not allowed.</summary>
public class InvalidStatusChangeException : TrackerException
{
    public InvalidStatusChangeException(WorkStatus from, WorkStatus to)
        : base($"A task cannot move from {from} to {to}.")
    {
        From = from;
        To = to;
    }

    /// <summary>The status the item had.</summary>
    public WorkStatus From { get; }

    /// <summary>The status that was refused.</summary>
    public WorkStatus To { get; }
}
