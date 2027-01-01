namespace TaskTracker.Core.Services;

/// <summary>Hands out whole numbers in order, so no two are the same.</summary>
public class IdGenerator
{
    private int _lastId;

    /// <summary>Returns the next unused ID.</summary>
    public int Next()
    {
        _lastId++;
        return _lastId;
    }

    /// <summary>Marks an ID loaded from a file as used, so it is never handed out again.</summary>
    public void MarkUsed(int id)
    {
        _lastId = Math.Max(_lastId, id);
    }
}
