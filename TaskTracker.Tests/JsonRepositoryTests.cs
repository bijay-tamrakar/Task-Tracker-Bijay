using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;
using TaskTracker.Core.Storage;

namespace TaskTracker.Tests;

[TestClass]
public sealed class JsonRepositoryTests : IDisposable
{
    private readonly TemporaryFolder _folder = new();
    private string TasksPath => _folder.FilePath("tasks.json");

    public void Dispose() => _folder.Dispose();

    private static BugTask CreateBug(int id, string title = "Bug")
    {
        return new BugTask(id, 1, title, "Sam", FixedClock.Today, Priority.High, Severity.Critical);
    }

    [TestMethod]
    public void SaveThenLoad_KeepsTheKindAndEveryValue()
    {
        BugTask bug = CreateBug(1, "Café \"login\"");
        bug.AddBlocker(2);
        FeatureTask feature = new(2, 1, "Dark mode", "Alex", FixedClock.Today, Priority.Low, 8);
        feature.ChangeStatus(WorkStatus.InProgress);
        JsonRepository<WorkItem> repository = new(TasksPath);

        repository.Save([bug, feature]);
        LoadResult<WorkItem> result = repository.Load();

        Assert.IsNull(result.Warning);
        BugTask loadedBug = (BugTask)result.Items[0];
        FeatureTask loadedFeature = (FeatureTask)result.Items[1];
        Assert.AreEqual(bug.Title, loadedBug.Title);
        Assert.AreEqual(bug.Deadline, loadedBug.Deadline);
        Assert.AreEqual(Severity.Critical, loadedBug.Severity);
        CollectionAssert.AreEqual(new[] { 2 }, loadedBug.BlockerIds.ToArray());
        Assert.AreEqual(8, loadedFeature.EffortPoints);
        Assert.AreEqual(WorkStatus.InProgress, loadedFeature.Status);
    }

    [TestMethod]
    public void Load_FirstRun_IsEmptyWithoutWarning()
    {
        LoadResult<WorkItem> result = new JsonRepository<WorkItem>(TasksPath).Load();

        Assert.IsEmpty(result.Items);
        Assert.IsNull(result.Warning);
    }

    [TestMethod]
    [DataRow("{ not json")]
    [DataRow("null")]
    [DataRow("[null]")]
    [DataRow("""[{"$type":"unknown","Id":1}]""")]
    [DataRow("""[{"$type":"bug","Id":1,"ProjectId":1,"Title":""}]""")]
    public void Load_DamagedFile_UsesBackupAndKeepsTheDamagedFile(string damagedText)
    {
        JsonRepository<WorkItem> repository = new(TasksPath);
        repository.Save([CreateBug(1, "In backup")]);
        repository.Save([CreateBug(1, "Newest")]);
        File.WriteAllText(TasksPath, damagedText);

        LoadResult<WorkItem> result = repository.Load();

        Assert.AreEqual("In backup", result.Items.Single().Title);
        Assert.IsNotNull(result.Warning);
        Assert.AreEqual(damagedText, File.ReadAllText(TasksPath + ".damaged"));
    }

    [TestMethod]
    public void Load_DamagedFileWithoutBackup_StartsEmptyWithWarning()
    {
        File.WriteAllText(TasksPath, "broken");

        LoadResult<WorkItem> result = new JsonRepository<WorkItem>(TasksPath).Load();

        Assert.IsEmpty(result.Items);
        Assert.IsNotNull(result.Warning);
    }

    [TestMethod]
    public void Load_MissingFileWithBackup_UsesBackup()
    {
        JsonRepository<Project> repository = new(_folder.FilePath("projects.json"));
        repository.Save([new Project(1, "Website", "Shop")]);
        repository.Save([new Project(1, "Website", "Shop")]);
        File.Delete(_folder.FilePath("projects.json"));

        LoadResult<Project> result = repository.Load();

        Assert.AreEqual("Shop", result.Items.Single().Description);
        Assert.IsNotNull(result.Warning);
    }

    [TestMethod]
    public void Save_FolderDoesNotExist_ThrowsStorageException()
    {
        JsonRepository<WorkItem> repository = new(_folder.FilePath(Path.Combine("missing", "tasks.json")));

        Assert.ThrowsExactly<StorageException>(() => repository.Save([CreateBug(1)]));
    }
}
