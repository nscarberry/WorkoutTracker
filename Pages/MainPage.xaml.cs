namespace WorkoutTracker.Pages;

public partial class MainPage : ContentPage
{
    private readonly List<string> _workouts = new();

    public MainPage()
    {
        InitializeComponent();
        WorkoutList.ItemsSource = _workouts;
    }

    private void AddWorkout_Clicked(object sender, EventArgs e)
    {
        var exercise = ExerciseEntry.Text;
        var sets = SetsEntry.Text;
        var reps = RepsEntry.Text;

        if (!string.IsNullOrWhiteSpace(exercise) && !string.IsNullOrWhiteSpace(sets) && !string.IsNullOrWhiteSpace(reps))
        {
            _workouts.Add($"{exercise} — {sets}×{reps}");
            WorkoutList.ItemsSource = null;
            WorkoutList.ItemsSource = _workouts;
            ExerciseEntry.Text = SetsEntry.Text = RepsEntry.Text = "";
        }
    }
}
