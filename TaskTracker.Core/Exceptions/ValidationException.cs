namespace TaskTracker.Core.Exceptions;

/// <summary>Raised when a value breaks a rule, such as an empty title.</summary>
public class ValidationException : TrackerException
{
    public ValidationException(string message) : base(message)
    {
    }
}
