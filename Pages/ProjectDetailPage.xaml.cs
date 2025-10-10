using WorkoutTracker.PageModels;

namespace WorkoutTracker.Pages;

public partial class ProjectDetailPage : ContentPage
{
    public ProjectDetailPage()
    {
        InitializeComponent();
        BindingContext = new ProjectDetailPageModel(); // add this if not already set in XAML
    }
}
