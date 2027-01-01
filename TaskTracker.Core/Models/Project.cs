namespace TaskTracker.Core.Models;

/// <summary>A named group of work items. Each item points to its project by ID.</summary>
public class Project : IEntity
{
    public Project(int id, string name, string? description = null)
    {
        Id = Guard.PositiveId(id, "Project ID");
        Name = Guard.RequiredText(name, "Project name");
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>The unique number of this project. It never changes.</summary>
    public int Id { get; }

    public string Name { get; }

    /// <summary>Optional extra detail. Empty when none was given.</summary>
    public string Description { get; }
}
