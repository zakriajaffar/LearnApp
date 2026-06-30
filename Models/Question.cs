using SQLite;

namespace LearnApp.Models;

[Table("questions")]
public class Question
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid TaskId { get; set; }

    // "mcq", "cloze", "short", "code"
    public string Type { get; set; } = "mcq";

    // Concept tag, e.g. "C# arrays". Powers grouping and (later) the concept graph.
    public string Concept { get; set; } = string.Empty;

    // JSON blob: prompt, options, answer, explanation, etc.
    // Stored as a string so a single table can hold every question type.
    public string Payload { get; set; } = "{}";
}