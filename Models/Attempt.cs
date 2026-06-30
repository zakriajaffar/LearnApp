using SQLite;

namespace LearnApp.Models;

// Every answer you give is logged here. Feeds the mistake journal and mastery stats.
[Table("attempts")]
public class Attempt
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid QuestionId { get; set; }

    public bool IsCorrect { get; set; }

    public string? UserAnswer { get; set; }

    public int MsSpent { get; set; }

    public DateTime TakenAt { get; set; } = DateTime.UtcNow;
}