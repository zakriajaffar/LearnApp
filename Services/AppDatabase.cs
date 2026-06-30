using LearnApp.Models;
using SQLite;

namespace LearnApp.Services;

// Single entry point for all local storage.
// Register this as a singleton in MauiProgram.cs and inject it where you need data.
public sealed class AppDatabase
{
    private SQLiteAsyncConnection? _db;

    // Lazily opens the connection and creates every table once.
    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is not null)
            return _db;

        var path = Path.Combine(FileSystem.AppDataDirectory, "learnapp.db3");
        _db = new SQLiteAsyncConnection(
            path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Course>();
        await _db.CreateTableAsync<Source>();
        await _db.CreateTableAsync<StudyTask>();
        await _db.CreateTableAsync<Question>();
        await _db.CreateTableAsync<ReviewState>();
        await _db.CreateTableAsync<Attempt>();

        return _db;
    }

    // ---- Generic helpers: work for any model registered above ----

    public async Task<List<T>> GetAllAsync<T>() where T : new()
        => await (await GetConnectionAsync()).Table<T>().ToListAsync();

    // Acts as an upsert: insert if new, replace if the primary key already exists.
    public async Task<int> SaveAsync<T>(T item)
        => await (await GetConnectionAsync()).InsertOrReplaceAsync(item);

    public async Task<int> DeleteAsync<T>(T item)
        => await (await GetConnectionAsync()).DeleteAsync(item);

    // ---- A few typed queries you'll reach for soon ----

    public async Task<List<Source>> GetSourcesForCourseAsync(Guid courseId)
        => await (await GetConnectionAsync())
            .Table<Source>().Where(s => s.CourseId == courseId).ToListAsync();

    public async Task<List<StudyTask>> GetTasksForSourceAsync(Guid sourceId)
        => await (await GetConnectionAsync())
            .Table<StudyTask>().Where(t => t.SourceId == sourceId)
            .OrderBy(t => t.SegmentIndex).ToListAsync();

    public async Task<List<Question>> GetQuestionsForTaskAsync(Guid taskId)
        => await (await GetConnectionAsync())
            .Table<Question>().Where(q => q.TaskId == taskId).ToListAsync();

    // Phase 2 builds the daily review queue on top of this.
    public async Task<List<ReviewState>> GetDueReviewsAsync(DateTime utcNow)
        => await (await GetConnectionAsync())
            .Table<ReviewState>().Where(r => r.DueAt <= utcNow).ToListAsync();
}