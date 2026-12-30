namespace TaskTracker.Core.Models;

/// <summary>How much damage a bug causes. The numbers are used in the urgency score.</summary>
public enum Severity
{
    Minor = 1,
    Major = 2,
    Critical = 3
}
