using TaskTracker.Core.Models;

namespace TaskTracker.Core.Searching;

/// <summary>Hand-written searches over tasks.</summary>
public static class WorkItemSearch
{
    /// <summary>
    /// Binary search: checks the middle item and throws away the half that cannot hold the ID.
    /// It takes O(log n) time, but only works if the list is sorted by ID.
    /// </summary>
    /// <returns>The task, or null if no task has this ID.</returns>
    public static WorkItem? BinarySearchById(IReadOnlyList<WorkItem> sortedById, int id)
    {
        int low = 0;
        int high = sortedById.Count - 1;

        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            WorkItem candidate = sortedById[middle];

            if (candidate.Id == id)
            {
                return candidate;
            }

            if (candidate.Id < id)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return null;
    }

    /// <summary>
    /// Linear search: checks every task for text in its title or assignee, ignoring capitals.
    /// It takes O(n) time, but needs no sorting and can find part of a word.
    /// </summary>
    public static List<WorkItem> LinearSearch(IEnumerable<WorkItem> items, string text)
    {
        List<WorkItem> matches = [];

        foreach (WorkItem item in items)
        {
            if (item.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                || item.Assignee.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(item);
            }
        }

        return matches;
    }
}
