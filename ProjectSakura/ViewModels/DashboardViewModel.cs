using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjectSakura.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private string senseiName = "Sensei Placeholder";

    [ObservableProperty]
    private string greeting = "Welcome to Project Sakura!";

    [ObservableProperty]
    private string description =
        "Your Sensei will appear here in Version 0.2.";

    [ObservableProperty]
    private string continueLearning =
        "No lesson started.";

    [ObservableProperty]
    private string dailyGoal =
        "Not Configured";

    [ObservableProperty]
    private string version =
        "v0.1.0-alpha.1";
}