using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class StatisticsPage : ContentPage
{
    public StatisticsPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}