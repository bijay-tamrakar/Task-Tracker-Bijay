namespace TaskTracker.Core.Events;

/// <summary>Observer pattern: something that wants to be told when the tracker changes.</summary>
public interface ITrackerObserver
{
    void OnTrackerEvent(TrackerEvent trackerEvent);
}
