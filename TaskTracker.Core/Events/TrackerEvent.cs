using TaskTracker.Core.Models;

namespace TaskTracker.Core.Events;

/// <summary>What kind of thing happened.</summary>
public enum TrackerEventType
{
    Started,
    Created,
    Edited,
    StatusChanged,
    Deleted,
    Undone,
    ReportSaved,
    Warning,
    Error
}

/// <summary>One thing that happened, sent to every observer.</summary>
/// <param name="Item">The task involved, or null when the event is not about a task.</param>
public record TrackerEvent(TrackerEventType Type, string Message, WorkItem? Item = null);
