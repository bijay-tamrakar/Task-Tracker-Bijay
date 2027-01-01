namespace TaskTracker.Core.Storage;

/// <summary>Loads and saves a collection, without saying where or how it is kept.</summary>
public interface IRepository<T>
{
    LoadResult<T> Load();

    void Save(IEnumerable<T> items);
}
