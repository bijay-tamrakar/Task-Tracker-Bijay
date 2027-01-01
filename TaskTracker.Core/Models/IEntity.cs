namespace TaskTracker.Core.Models;

/// <summary>Anything that is stored and found by a unique ID.</summary>
public interface IEntity
{
    int Id { get; }
}
