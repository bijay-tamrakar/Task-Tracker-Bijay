using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;

namespace TaskTracker.Tests;

[TestClass]
public class WorkItemTests
{
    // A fixed date keeps the results the same whichever day the tests run.
    private static readonly DateOnly Today = new(2026, 1, 15);

    private static BugTask CreateBug(int daysUntilDeadline = 30, Priority priority = Priority.Medium,
        Severity severity = Severity.Minor)
    {
        return new BugTask(1, 1, "Login fails", "Sam", Today.AddDays(daysUntilDeadline), priority, severity);
    }

    private static FeatureTask CreateFeature(int effortPoints)
    {
        return new FeatureTask(2, 1, "Dark mode", "Alex", Today.AddDays(30), Priority.Medium, effortPoints);
    }

    /// <summary>Creates a bug and walks it along legal moves to the wanted status.</summary>
    private static BugTask CreateBugWithStatus(WorkStatus status, int daysUntilDeadline = 30)
    {
        BugTask bug = CreateBug(daysUntilDeadline);
        WorkStatus[] path = [WorkStatus.InProgress, WorkStatus.InReview, WorkStatus.Done];

        foreach (WorkStatus next in path)
        {
            if (bug.Status == status)
            {
                break;
            }

            bug.ChangeStatus(next);
        }

        return bug;
    }

    [TestMethod]
    public void Constructor_ValidValues_StartsAsToDoWithTrimmedText()
    {
        BugTask bug = new(1, 1, "  Login fails  ", " Sam ", Today, Priority.High, Severity.Major);

        Assert.AreEqual("Login fails", bug.Title);
        Assert.AreEqual("Sam", bug.Assignee);
        Assert.AreEqual(WorkStatus.ToDo, bug.Status);
    }

    [TestMethod]
    [DataRow(0, 1, "Title", "Sam")]
    [DataRow(1, 0, "Title", "Sam")]
    [DataRow(1, 1, "   ", "Sam")]
    [DataRow(1, 1, "Title", "")]
    public void Constructor_InvalidValues_ThrowsValidationException(int id, int projectId, string title, string assignee)
    {
        Assert.ThrowsExactly<ValidationException>(
            () => new BugTask(id, projectId, title, assignee, Today, Priority.Low, Severity.Minor));
    }

    [TestMethod]
    public void Constructor_UnknownEnumValue_ThrowsValidationException()
    {
        Assert.ThrowsExactly<ValidationException>(() => CreateBug(priority: (Priority)99));
        Assert.ThrowsExactly<ValidationException>(() => CreateBug(severity: (Severity)99));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(21)]
    public void FeatureTask_EffortOutsideRange_ThrowsValidationException(int effortPoints)
    {
        Assert.ThrowsExactly<ValidationException>(() => CreateFeature(effortPoints));
    }

    [TestMethod]
    public void ChangeStatus_EveryPossibleMove_AllowsOnlyTheLegalOnes()
    {
        HashSet<(WorkStatus, WorkStatus)> legalMoves =
        [
            (WorkStatus.ToDo, WorkStatus.InProgress),
            (WorkStatus.InProgress, WorkStatus.InReview),
            (WorkStatus.InReview, WorkStatus.InProgress),
            (WorkStatus.InReview, WorkStatus.Done),
            (WorkStatus.Done, WorkStatus.InProgress)
        ];

        foreach (WorkStatus from in Enum.GetValues<WorkStatus>())
        {
            foreach (WorkStatus to in Enum.GetValues<WorkStatus>())
            {
                BugTask bug = CreateBugWithStatus(from);

                if (legalMoves.Contains((from, to)))
                {
                    bug.ChangeStatus(to);
                    Assert.AreEqual(to, bug.Status);
                }
                else
                {
                    InvalidStatusChangeException error =
                        Assert.ThrowsExactly<InvalidStatusChangeException>(() => bug.ChangeStatus(to));
                    Assert.AreEqual(from, error.From);
                    Assert.AreEqual(to, error.To);
                    Assert.AreEqual(from, bug.Status, "A refused move must not change the status.");
                }
            }
        }
    }

    [TestMethod]
    public void CalculateUrgency_CalledThroughBaseClass_UsesEachSubclassFormula()
    {
        WorkItem bug = CreateBug(severity: Severity.Critical);
        WorkItem feature = CreateFeature(effortPoints: 8);

        Assert.AreEqual(50, bug.CalculateUrgency(Today));     // priority 20 + severity 30
        Assert.AreEqual(28, feature.CalculateUrgency(Today)); // priority 20 + effort 8
    }

    [TestMethod]
    [DataRow(-1, 80)] // overdue: 50 + priority 20 + severity 10
    [DataRow(0, 60)]
    [DataRow(2, 60)]
    [DataRow(3, 45)]
    [DataRow(7, 45)]
    [DataRow(8, 30)]
    public void CalculateUrgency_CloserDeadline_ScoresHigher(int daysUntilDeadline, int expected)
    {
        Assert.AreEqual(expected, CreateBug(daysUntilDeadline).CalculateUrgency(Today));
    }

    [TestMethod]
    public void CalculateUrgency_DoneItem_IsZero()
    {
        FeatureTask feature = CreateFeature(effortPoints: 8);
        feature.ChangeStatus(WorkStatus.InProgress);
        feature.ChangeStatus(WorkStatus.InReview);
        feature.ChangeStatus(WorkStatus.Done);

        Assert.AreEqual(0, CreateBugWithStatus(WorkStatus.Done, -5).CalculateUrgency(Today));
        Assert.AreEqual(0, feature.CalculateUrgency(Today));
    }

    [TestMethod]
    [DataRow(-1, true)]
    [DataRow(0, false)] // due today is not overdue yet
    [DataRow(1, false)]
    public void IsOverdue_UnfinishedItem_DependsOnDeadline(int daysUntilDeadline, bool expected)
    {
        Assert.AreEqual(expected, CreateBug(daysUntilDeadline).IsOverdue(Today));
    }

    [TestMethod]
    public void IsOverdue_DoneItemWithPastDeadline_IsFalse()
    {
        Assert.IsFalse(CreateBugWithStatus(WorkStatus.Done, -5).IsOverdue(Today));
    }
}
