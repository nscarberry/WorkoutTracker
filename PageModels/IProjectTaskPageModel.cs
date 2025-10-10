using CommunityToolkit.Mvvm.Input;
using WorkoutTracker.Models;

namespace WorkoutTracker.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}