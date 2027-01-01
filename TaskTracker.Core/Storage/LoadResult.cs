namespace TaskTracker.Core.Storage;

/// <summary>The loaded items, with a warning if something had to be recovered.</summary>
public record LoadResult<T>(List<T> Items, string? Warning = null);
