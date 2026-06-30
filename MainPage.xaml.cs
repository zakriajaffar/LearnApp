using LearnApp.Models;
using LearnApp.Services;

namespace LearnApp;

public partial class MainPage : ContentPage
{
    private readonly AppDatabase _db;

    public MainPage(AppDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
        await _db.SaveAsync(new Course { Name = $"Test course {DateTime.Now:HH:mm:ss}" });
        var courses = await _db.GetAllAsync<Course>();
        await DisplayAlert("SQLite works", $"Courses stored: {courses.Count}", "Nice");
    }
}