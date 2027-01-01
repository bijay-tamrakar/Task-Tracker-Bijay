using System.Globalization;
using System.Text;
using TaskTracker.Core.Exceptions;
using TaskTracker.Core.Models;
using TaskTracker.Core.Sorting;

namespace TaskTracker.Core.Reports;

/// <summary>Creates a CSV report of tasks that are overdue or due in the next seven days.</summary>
public static class DeadlineReport
{
    /// <summary>Returns the tasks that belong in the report, earliest deadline first.</summary>
    public static List<WorkItem> SelectItems(IEnumerable<WorkItem> items, DateOnly today)
    {
        List<WorkItem> selected = items.Where(item => item.IsOverdue(today) || item.IsDueSoon(today)).ToList();
        return MergeSorter.Sort(selected, new DeadlineSort());
    }

    /// <summary>Turns the chosen tasks into CSV text with a heading row.</summary>
    public static string BuildCsv(IEnumerable<WorkItem> items, DateOnly today)
    {
        StringBuilder csv = new();
        csv.AppendLine("Reason,ID,Title,Assignee,Deadline,Priority,Status,Urgency");

        foreach (WorkItem item in SelectItems(items, today))
        {
            string[] values =
            [
                item.IsOverdue(today) ? "Overdue" : "Due soon",
                item.Id.ToString(),
                item.Title,
                item.Assignee,
                item.Deadline.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                item.Priority.ToString(),
                item.Status.ToString(),
                item.CalculateUrgency(today).ToString()
            ];

            csv.AppendLine(string.Join(',', values.Select(Escape)));
        }

        return csv.ToString();
    }

    /// <summary>Writes the report to a file.</summary>
    public static void Save(string path, IEnumerable<WorkItem> items, DateOnly today)
    {
        try
        {
            // The UTF-8 mark at the start helps Excel show accented letters correctly.
            File.WriteAllText(path, BuildCsv(items, today), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"The report could not be saved: {error.Message}");
        }
    }

    /// <summary>Puts quotes round a value that contains a comma, quote or new line.</summary>
    private static string Escape(string value)
    {
        bool needsQuotes = value.IndexOfAny([',', '"', '\r', '\n']) >= 0;
        return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }
}
