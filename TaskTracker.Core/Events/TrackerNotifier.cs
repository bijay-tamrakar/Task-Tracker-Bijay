namespace TaskTracker.Core.Events;

/// <summary>Passes each event to every subscribed observer, without knowing what they do with it.</summary>
public class TrackerNotifier
{
    private readonly List<ITrackerObserver> _observers = [];

    public void Subscribe(ITrackerObserver observer)
    {
        _observers.Add(observer);
    }

    public void Notify(TrackerEvent trackerEvent)
    {
        foreach (ITrackerObserver observer in _observers)
        {
            observer.OnTrackerEvent(trackerEvent);
        }
    }
}
