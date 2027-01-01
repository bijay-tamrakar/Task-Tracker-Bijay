using TaskTracker.Core.Events;
using TaskTracker.Core.Models;

namespace TaskTracker.Tests;

[TestClass]
public class ObserverTests
{
    [TestMethod]
    public void FileLogger_AddsOneTimestampedLinePerEvent()
    {
        using TemporaryFolder folder = new();
        string path = folder.FilePath("log.txt");
        FileLogger logger = new(path, new FixedClock());

        logger.OnTrackerEvent(new TrackerEvent(TrackerEventType.Created, "First"));
        logger.OnTrackerEvent(new TrackerEvent(TrackerEventType.Error, "Second"));

        CollectionAssert.AreEqual(
            new[] { "2026-01-15 12:00:00 [Created] First", "2026-01-15 12:00:00 [Error] Second" },
            File.ReadAllLines(path));
    }

    [TestMethod]
    public void FileLogger_FileCannotBeWritten_DoesNotThrow()
    {
        using TemporaryFolder folder = new();
        FileLogger logger = new(folder.FilePath(Path.Combine("missing", "log.txt")), new FixedClock());

        logger.OnTrackerEvent(new TrackerEvent(TrackerEventType.Created, "Lost"));
    }

    [TestMethod]
    [DataRow(Severity.Critical, TrackerEventType.Created, 1)]
    [DataRow(Severity.Major, TrackerEventType.Created, 0)]
    [DataRow(Severity.Critical, TrackerEventType.Deleted, 0)]
    public void ConsoleAlert_OnlyShowsNewOrEditedCriticalBugs(Severity severity, TrackerEventType type, int expected)
    {
        List<string> shown = [];
        ConsoleAlert alert = new(shown.Add);
        BugTask bug = new(1, 1, "Crash", "Sam", FixedClock.Today, Priority.Low, severity);

        alert.OnTrackerEvent(new TrackerEvent(type, "Event", bug));

        Assert.HasCount(expected, shown);
    }
}
