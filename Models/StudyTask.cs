using SQLite;

namespace LearnApp.Models;

// A segment of a Source (~20-30 min of video) that becomes one task of ~10 questions.
// Named StudyTask, NOT Task, to avoid clashing with System.Threading.Tasks.Task.
[Table("tasks")]
public class StudyTask
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid SourceId { get; set; }

    public int SegmentIndex { get; set; }

    public string Title { get; set; } = string.Empty;

    // e.g. "00:00-25:00"
    public string? TimestampRange { get; set; }

    // "new", "in_progress", "done"
    public string Status { get; set; } = "new";
}