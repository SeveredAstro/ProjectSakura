using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}