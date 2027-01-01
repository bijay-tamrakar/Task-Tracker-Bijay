using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;

namespace TaskTracker.Core.Storage;

/// <summary>Keeps a collection in a JSON file, with a backup of the version before it.</summary>
public class JsonRepository<T> : IRepository<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // Save enum names, such as "High", and refuse numbers that have no name.
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    private readonly string _path;
    private readonly string _backupPath;
    private readonly string _temporaryPath;

    public JsonRepository(string path)
    {
        _path = path;
        _backupPath = path + ".bak";
        _temporaryPath = path + ".tmp";
    }

    /// <summary>Loads the file. If it is missing or damaged, tries the backup, then starts empty.</summary>
    public LoadResult<T> Load()
    {
        string name = Path.GetFileName(_path);

        try
        {
            bool mainExists = File.Exists(_path);

            if (mainExists && TryRead(_path, out List<T> items))
            {
                return new LoadResult<T>(items);
            }

            if (mainExists)
            {
                // Move the damaged file aside: the user may want to repair it,
                // and the next save must not copy it over the good backup.
                File.Move(_path, _path + ".damaged", overwrite: true);
            }

            string problem = mainExists ? "was damaged and has been kept as " + name + ".damaged" : "was missing";

            if (File.Exists(_backupPath) && TryRead(_backupPath, out List<T> backupItems))
            {
                return new LoadResult<T>(backupItems, $"{name} {problem}. The backup was loaded instead.");
            }

            bool isFirstRun = !mainExists && !File.Exists(_backupPath);
            string? warning = isFirstRun ? null : $"{name} {problem}. There was no usable backup, so it starts empty.";
            return new LoadResult<T>([], warning);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"{name} could not be read: {error.Message}");
        }
    }

    /// <summary>Writes a temporary file first, so a crash part way through cannot damage the real one.</summary>
    public void Save(IEnumerable<T> items)
    {
        try
        {
            File.WriteAllText(_temporaryPath, JsonSerializer.Serialize(items.ToList(), Options));

            if (File.Exists(_path))
            {
                File.Replace(_temporaryPath, _path, _backupPath);
            }
            else
            {
                File.Move(_temporaryPath, _path);
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"{Path.GetFileName(_path)} could not be saved: {error.Message}");
        }
    }

    /// <summary>Reads one file. Returns false if its contents are not valid.</summary>
    private static bool TryRead(string path, out List<T> items)
    {
        items = [];

        try
        {
            List<T>? loaded = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), Options);

            // "null", empty entries and repeated IDs are valid JSON but not valid data.
            if (loaded is null || loaded.Any(item => item is null)
                || loaded.DistinctBy(item => item.Id).Count() != loaded.Count)
            {
                return false;
            }

            items = loaded;
            return true;
        }
        catch (Exception error) when (error is JsonException or NotSupportedException or TrackerException)
        {
            // Broken JSON, an unknown kind of task, or a value the model classes refuse.
            return false;
        }
    }
}
