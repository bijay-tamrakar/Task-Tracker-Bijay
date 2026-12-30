namespace TaskTracker.Core.Exceptions;

/// <summary>Base class for every error this application raises on purpose.</summary>
public abstract class TrackerException : Exception
{
    protected TrackerException(string message) : base(message)
    {
    }
}
