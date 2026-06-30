using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        BindingContext = new DashboardViewModel();
    }
}