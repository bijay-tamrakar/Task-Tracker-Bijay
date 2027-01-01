using TaskTracker.Core.Models;

namespace TaskTracker.Core.Events;

/// <summary>Shows an alert when a critical bug is created or edited.</summary>
public class ConsoleAlert : ITrackerObserver
{
    private readonly Action<string> _show;

    /// <param name="show">The method that displays the text. Passing it in keeps Console out of this project.</param>
    public ConsoleAlert(Action<string> show)
    {
        _show = show;
    }

    public void OnTrackerEvent(TrackerEvent trackerEvent)
    {
        bool isNewOrEdited = trackerEvent.Type is TrackerEventType.Created or TrackerEventType.Edited;

        if (isNewOrEdited && trackerEvent.Item is BugTask { Severity: Severity.Critical } bug
            && bug.Status != WorkStatus.Done)
        {
            _show($"CRITICAL BUG: #{bug.Id} {bug.Title} (assigned to {bug.Assignee})");
        }
    }
}
