using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WorkoutTracker.PageModels;

public partial class PlateCalculatorPageModel : ObservableObject
{
    [ObservableProperty]
    private string _targetWeight;

    [ObservableProperty]
    private ObservableCollection<string> _plateBreakdown = new();

    private readonly double[] plateSizes = { 45, 35, 25, 10, 5, 2.5 };

    public PlateCalculatorPageModel() { }

    [RelayCommand]
    private void CalculatePlates()
    {
        PlateBreakdown.Clear();

        if (!double.TryParse(TargetWeight, out double target))
        {
            PlateBreakdown.Add("Enter a valid number!");
            return;
        }

        double barWeight = 45;
        if (target < barWeight)
        {
            PlateBreakdown.Add("Target must be at least 45 lbs");
            return;
        }

        double remaining = target - barWeight;
        var plates = new List<string>();

        foreach (var plate in plateSizes)
        {
            int count = (int)(remaining / (plate * 2));
            if (count > 0)
            {
                plates.Add($"{count} x {plate} lb plates per side");
                remaining -= count * plate * 2;
            }
        }

        if (plates.Count == 0)
            PlateBreakdown.Add("No plates needed");
        else
            foreach (var p in plates)
                PlateBreakdown.Add(p);
    }
}
