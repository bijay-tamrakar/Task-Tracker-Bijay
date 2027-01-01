namespace TaskTracker.Core.Events;

/// <summary>Adds a line with the date and time to a text file for every event.</summary>
public class FileLogger : ITrackerObserver
{
    private readonly string _path;
    private readonly TimeProvider _clock;

    public FileLogger(string path, TimeProvider clock)
    {
        _path = path;
        _clock = clock;
    }

    public void OnTrackerEvent(TrackerEvent trackerEvent)
    {
        string time = _clock.GetLocalNow().ToString("yyyy-MM-dd HH:mm:ss");
        string line = $"{time} [{trackerEvent.Type}] {trackerEvent.Message}{Environment.NewLine}";

        try
        {
            File.AppendAllText(_path, line);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Losing one log line is better than stopping the user's work.
        }
    }
}
