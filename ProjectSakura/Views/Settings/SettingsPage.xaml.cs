using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}