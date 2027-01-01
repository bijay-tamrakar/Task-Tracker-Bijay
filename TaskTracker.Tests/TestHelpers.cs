namespace TaskTracker.Tests;

/// <summary>A clock that is always noon on 15 January 2026, so results never depend on the real date.</summary>
internal class FixedClock : TimeProvider
{
    public static readonly DateOnly Today = new(2026, 1, 15);

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
}

/// <summary>A new empty folder that is deleted when the test ends.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    private readonly string _path = Directory.CreateTempSubdirectory("TaskTrackerTests").FullName;

    public string FilePath(string name) => Path.Combine(_path, name);

    public void Dispose() => Directory.Delete(_path, recursive: true);
}
