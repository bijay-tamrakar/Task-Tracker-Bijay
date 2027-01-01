namespace TaskTracker.Core.Exceptions;

/// <summary>Raised when a file cannot be read or written.</summary>
public class StorageException : TrackerException
{
    public StorageException(string message) : base(message)
    {
    }
}
