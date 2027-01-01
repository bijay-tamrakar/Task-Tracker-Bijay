using System.Diagnostics;
using TaskTracker.Core.Models;
using TaskTracker.Core.Services;

namespace TaskTracker.Core.Sorting;

/// <summary>The average time each sort took, and whether both gave the same order.</summary>
public record SortComparisonResult(string StrategyName, double MergeSortMicroseconds,
    double ListSortMicroseconds, bool SameOrder);

/// <summary>Compares the hand-written merge sort with the built-in List.Sort.</summary>
public static class SortComparison
{
    private const int Runs = 200;

    /// <summary>Creates sample tasks. The same seed always gives the same tasks.</summary>
    public static List<WorkItem> GenerateItems(int count, DateOnly today, int seed = 2007)
    {
        Random random = new(seed);
        WorkItemFactory factory = new(new IdGenerator());
        List<WorkItem> items = [];

        for (int number = 1; number <= count; number++)
        {
            DateOnly deadline = today.AddDays(random.Next(-30, 61));
            Priority priority = (Priority)random.Next(1, 5);

            if (random.Next(2) == 0)
            {
                Severity severity = (Severity)random.Next(1, 4);
                items.Add(factory.CreateBug(1, $"Bug {number}", "Tester", deadline, priority, severity));
            }
            else
            {
                int effort = random.Next(FeatureTask.MinEffortPoints, FeatureTask.MaxEffortPoints + 1);
                items.Add(factory.CreateFeature(1, $"Feature {number}", "Tester", deadline, priority, effort));
            }
        }

        return items;
    }

    /// <summary>Sorts the same items both ways many times and averages the time.</summary>
    public static SortComparisonResult Compare(List<WorkItem> items, ISortStrategy strategy)
    {
        // One untimed run of each lets .NET compile the code before the clock starts.
        List<WorkItem> merged = MergeSorter.Sort(items, strategy);
        List<WorkItem> builtIn = SortWithList(items, strategy);
        bool sameOrder = merged.SequenceEqual(builtIn);

        double mergeTime = AverageMicroseconds(() => MergeSorter.Sort(items, strategy));
        double listTime = AverageMicroseconds(() => SortWithList(items, strategy));

        return new SortComparisonResult(strategy.Name, mergeTime, listTime, sameOrder);
    }

    private static List<WorkItem> SortWithList(List<WorkItem> items, ISortStrategy strategy)
    {
        List<WorkItem> copy = [.. items]; // List.Sort changes the list, so sort a copy
        copy.Sort(strategy);
        return copy;
    }

    private static double AverageMicroseconds(Action sort)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int run = 0; run < Runs; run++)
        {
            sort();
        }

        return stopwatch.Elapsed.TotalMicroseconds / Runs;
    }
}
