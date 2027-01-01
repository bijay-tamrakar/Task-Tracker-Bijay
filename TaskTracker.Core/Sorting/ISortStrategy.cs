using TaskTracker.Core.Models;

namespace TaskTracker.Core.Sorting;

/// <summary>Strategy pattern: one way of deciding which of two tasks comes first.</summary>
public interface ISortStrategy : IComparer<WorkItem>
{
    string Name { get; }
}
