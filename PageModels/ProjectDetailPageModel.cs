using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WorkoutTracker.Models;

namespace WorkoutTracker.PageModels;

public partial class ProjectDetailPageModel : ObservableObject
{
    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string _description;

    [ObservableProperty]
    private ObservableCollection<string> _categories;

    [ObservableProperty]
    private string _category;

    [ObservableProperty]
    private int _categoryIndex;

    [ObservableProperty]
    private ObservableCollection<IconData> _icons;

    [ObservableProperty]
    private IconData _icon;

    [ObservableProperty]
    private ObservableCollection<Tag> _allTags;

    [ObservableProperty]
    private ObservableCollection<TaskItem> _tasks;

    public ProjectDetailPageModel()
    {
        Categories = new ObservableCollection<string> { "Strength", "Cardio", "Flexibility" };
        Icons = new ObservableCollection<IconData>
        {
            new IconData { Icon = "🏋️", Description = "Weightlifting" },
            new IconData { Icon = "🏃", Description = "Running" },
            new IconData { Icon = "🧘", Description = "Yoga" }
        };
        AllTags = new ObservableCollection<Tag>();
        Tasks = new ObservableCollection<TaskItem>();

        SaveCommand = new AsyncRelayCommand(OnSaveAsync);
        DeleteCommand = new AsyncRelayCommand(OnDeleteAsync);
        AddTaskCommand = new AsyncRelayCommand(OnAddTaskAsync);
        CleanTasksCommand = new AsyncRelayCommand(OnCleanTasksAsync);
        TaskCompletedCommand = new AsyncRelayCommand<TaskItem>(OnTaskCompletedAsync);
    }

    // Commands
    public IAsyncRelayCommand SaveCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand AddTaskCommand { get; }
    public IAsyncRelayCommand CleanTasksCommand { get; }
    public IAsyncRelayCommand<TaskItem> TaskCompletedCommand { get; }

    // Command Handlers
    private async Task OnSaveAsync()
    {
        await Shell.Current.DisplayAlert("Saved", "Project saved successfully", "OK");
    }

    private async Task OnDeleteAsync()
    {
        await Shell.Current.DisplayAlert("Deleted", "Project deleted", "OK");
    }

    private async Task OnAddTaskAsync()
    {
        Tasks.Add(new TaskItem { Title = "New Task" });
        await Task.CompletedTask;
    }

    private async Task OnCleanTasksAsync()
    {
        Tasks.Clear();
        await Task.CompletedTask;
    }

    private async Task OnTaskCompletedAsync(TaskItem task)
    {
        task.IsCompleted = !task.IsCompleted;
        await Task.CompletedTask;
    }
}

// Supporting models
public class IconData
{
    public string Icon { get; set; }
    public string Description { get; set; }
}

public class TaskItem
{
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}
