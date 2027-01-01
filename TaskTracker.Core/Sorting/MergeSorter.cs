namespace TaskTracker.Core.Sorting;

/// <summary>A hand-written merge sort. It takes O(n log n) time, even in the worst case.</summary>
public static class MergeSorter
{
    /// <summary>Returns a new sorted list and leaves the original unchanged.</summary>
    public static List<T> Sort<T>(IReadOnlyList<T> items, IComparer<T> comparer)
    {
        if (items.Count <= 1)
        {
            return items.ToList(); // nothing to sort, so the splitting stops here
        }

        int middle = items.Count / 2;
        List<T> left = Sort(items.Take(middle).ToList(), comparer);
        List<T> right = Sort(items.Skip(middle).ToList(), comparer);

        return Merge(left, right, comparer);
    }

    /// <summary>Joins two sorted lists by repeatedly taking the smaller front item.</summary>
    private static List<T> Merge<T>(List<T> left, List<T> right, IComparer<T> comparer)
    {
        List<T> merged = new(left.Count + right.Count);
        int leftIndex = 0;
        int rightIndex = 0;

        while (leftIndex < left.Count && rightIndex < right.Count)
        {
            // "<=" takes the left item on a tie, which keeps equal items in their original order.
            if (comparer.Compare(left[leftIndex], right[rightIndex]) <= 0)
            {
                merged.Add(left[leftIndex]);
                leftIndex++;
            }
            else
            {
                merged.Add(right[rightIndex]);
                rightIndex++;
            }
        }

        // One list is used up, so the rest of the other is already in order.
        merged.AddRange(left.Skip(leftIndex));
        merged.AddRange(right.Skip(rightIndex));
        return merged;
    }
}
