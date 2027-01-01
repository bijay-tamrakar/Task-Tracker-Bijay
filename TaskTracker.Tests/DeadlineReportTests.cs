using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;
using TaskTracker.Core.Reports;

namespace TaskTracker.Tests;

[TestClass]
public class DeadlineReportTests
{
    private static BugTask CreateBug(int id, string title, int daysUntilDeadline)
    {
        return new BugTask(id, 1, title, "Sam", FixedClock.Today.AddDays(daysUntilDeadline),
            Priority.Medium, Severity.Minor);
    }

    [TestMethod]
    public void BuildCsv_ListsOnlyOverdueAndDueSoon_EarliestFirst()
    {
        BugTask finished = CreateBug(4, "Finished", -3);
        finished.ChangeStatus(WorkStatus.InProgress);
        finished.ChangeStatus(WorkStatus.InReview);
        finished.ChangeStatus(WorkStatus.Done);
        List<WorkItem> items =
        [
            CreateBug(1, "Due in a week", 7),
            CreateBug(2, "Overdue, \"urgent\"", -1),
            CreateBug(3, "Later", 8),
            finished
        ];

        string[] lines = DeadlineReport.BuildCsv(items, FixedClock.Today)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        CollectionAssert.AreEqual(new[]
        {
            "Reason,ID,Title,Assignee,Deadline,Priority,Status,Urgency",
            "Overdue,2,\"Overdue, \"\"urgent\"\"\",Sam,2026-01-14,Medium,ToDo,80",
            "Due soon,1,Due in a week,Sam,2026-01-22,Medium,ToDo,45"
        }, lines);
    }

    [TestMethod]
    public void Save_WritesTheFile_OrGivesAClearError()
    {
        using TemporaryFolder folder = new();
        List<WorkItem> items = [CreateBug(1, "Overdue", -1)];

        DeadlineReport.Save(folder.FilePath("report.csv"), items, FixedClock.Today);

        Assert.HasCount(2, File.ReadAllLines(folder.FilePath("report.csv")));
        Assert.ThrowsExactly<StorageException>(() => DeadlineReport.Save(
            folder.FilePath(Path.Combine("missing", "report.csv")), items, FixedClock.Today));
    }
}
