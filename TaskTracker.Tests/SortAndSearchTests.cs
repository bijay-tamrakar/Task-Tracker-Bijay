using TaskTracker.Core.Models;
using TaskTracker.Core.Searching;
using TaskTracker.Core.Sorting;

namespace TaskTracker.Tests;

[TestClass]
public class SortAndSearchTests
{
    private static readonly List<WorkItem> Items = SortComparison.GenerateItems(200, FixedClock.Today);

    [TestMethod]
    public void MergeSort_200Tasks_MatchesListSortForEveryStrategy()
    {
        ISortStrategy[] strategies =
            [new IdSort(), new DeadlineSort(), new PrioritySort(), new UrgencySort(FixedClock.Today)];

        foreach (ISortStrategy strategy in strategies)
        {
            List<WorkItem> expected = [.. Items];
            expected.Sort(strategy);

            CollectionAssert.AreEqual(expected, MergeSorter.Sort(Items, strategy), strategy.Name);
        }
    }

    [TestMethod]
    public void Strategies_PutTheMostImportantTaskFirst()
    {
        Assert.AreEqual(Items.Min(item => item.Deadline), MergeSorter.Sort(Items, new DeadlineSort())[0].Deadline);
        Assert.AreEqual(Items.Max(item => item.Priority), MergeSorter.Sort(Items, new PrioritySort())[0].Priority);
        Assert.AreEqual(Items.Max(item => item.CalculateUrgency(FixedClock.Today)),
            MergeSorter.Sort(Items, new UrgencySort(FixedClock.Today))[0].CalculateUrgency(FixedClock.Today));
    }

    [TestMethod]
    public void MergeSort_EqualItems_KeepTheirOriginalOrder()
    {
        string[] words = ["bb", "a", "cc", "d"];
        Comparer<string> byLength = Comparer<string>.Create((x, y) => x.Length.CompareTo(y.Length));

        CollectionAssert.AreEqual(new[] { "a", "d", "bb", "cc" }, MergeSorter.Sort(words, byLength));
        Assert.IsEmpty(MergeSorter.Sort(Array.Empty<string>(), byLength));
    }

    [TestMethod]
    public void SortComparison_BothSortsGiveTheSameOrder()
    {
        Assert.IsTrue(SortComparison.Compare(Items, new UrgencySort(FixedClock.Today)).SameOrder);
    }

    [TestMethod]
    public void BinarySearch_FindsEveryIdAndRejectsMissingOnes()
    {
        // Keep only even IDs, so there are gaps to search for as well.
        List<WorkItem> sorted = MergeSorter.Sort(Items.Where(item => item.Id % 2 == 0).ToList(), new IdSort());

        for (int id = 0; id <= 202; id++)
        {
            WorkItem? expected = sorted.Find(item => item.Id == id);
            Assert.AreSame(expected, WorkItemSearch.BinarySearchById(sorted, id));
        }

        Assert.IsNull(WorkItemSearch.BinarySearchById([], 1));
    }

    [TestMethod]
    public void LinearSearch_MatchesTitleOrAssigneeInAnyCase()
    {
        List<WorkItem> items =
        [
            new BugTask(1, 1, "Login fails", "Sam", FixedClock.Today, Priority.Low, Severity.Minor),
            new BugTask(2, 1, "Slow page", "Logan", FixedClock.Today, Priority.Low, Severity.Minor),
            new BugTask(3, 1, "Typo", "Alex", FixedClock.Today, Priority.Low, Severity.Minor)
        ];

        CollectionAssert.AreEqual(new[] { 1, 2 },
            WorkItemSearch.LinearSearch(items, "LOG").Select(item => item.Id).ToArray());
        Assert.IsEmpty(WorkItemSearch.LinearSearch(items, "missing"));
    }
}
