using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;

namespace TaskTracker.Tests;

[TestClass]
public class ProjectTests
{
    [TestMethod]
    public void Constructor_ValidValues_TrimsTextAndAllowsNoDescription()
    {
        Project project = new(1, "  Website  ");

        Assert.AreEqual("Website", project.Name);
        Assert.AreEqual(string.Empty, project.Description);
    }

    [TestMethod]
    [DataRow(0, "Website")]
    [DataRow(1, " ")]
    public void Constructor_InvalidValues_ThrowsValidationException(int id, string name)
    {
        Assert.ThrowsExactly<ValidationException>(() => new Project(id, name));
    }
}
