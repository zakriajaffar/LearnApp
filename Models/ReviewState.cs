using SQLite;

namespace LearnApp.Models;

// One row per Question: the FSRS scheduling state that drives the daily review queue.
[Table("review_states")]
public class ReviewState
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed, Unique]
    public Guid QuestionId { get; set; }

    // FSRS memory model values.
    public double Stability { get; set; }

    public double Difficulty { get; set; }

    // When this question is next due to be reviewed.
    public DateTime DueAt { get; set; } = DateTime.UtcNow;

    public int Reps { get; set; }

    public int Lapses { get; set; }

    public DateTime? LastReviewedAt { get; set; }
}