using SQLite;

namespace LearnApp.Models;

// One learning source = a day's target (e.g. a 6-hour video, a PDF).
[Table("sources")]
public class Source
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid CourseId { get; set; }

    public string Title { get; set; } = string.Empty;

    // "video", "pdf", "article", ...
    public string Type { get; set; } = "video";

    // "new", "in_progress", "done"
    public string Status { get; set; } = "new";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}