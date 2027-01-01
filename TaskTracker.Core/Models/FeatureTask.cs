using TaskTracker.Core.Exceptions;

namespace TaskTracker.Core.Models;

/// <summary>A task to build something new.</summary>
public class FeatureTask : WorkItem
{
    /// <summary>The smallest effort a feature can have.</summary>
    public const int MinEffortPoints = 1;

    /// <summary>The largest effort a feature can have.</summary>
    public const int MaxEffortPoints = 20;

    public FeatureTask(int id, int projectId, string title, string assignee, DateOnly deadline,
        Priority priority, int effortPoints)
        : base(id, projectId, title, assignee, deadline, priority)
    {
        ChangeEffort(effortPoints);
    }

    /// <summary>An estimate of how much work the feature needs.</summary>
    public int EffortPoints { get; private set; }

    /// <summary>Sets a new effort estimate after checking it is in range.</summary>
    public void ChangeEffort(int effortPoints)
    {
        if (effortPoints < MinEffortPoints || effortPoints > MaxEffortPoints)
        {
            throw new ValidationException(
                $"Effort points must be between {MinEffortPoints} and {MaxEffortPoints}.");
        }

        EffortPoints = effortPoints;
    }

    /// <inheritdoc />
    /// <remarks>A feature adds its effort, because bigger work must be started earlier.</remarks>
    public override int CalculateUrgency(DateOnly today)
    {
        if (Status == WorkStatus.Done)
        {
            return 0;
        }

        return CalculateBaseUrgency(today) + EffortPoints;
    }
}
