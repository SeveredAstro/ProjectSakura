using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class StudyPage : ContentPage
{
    public StudyPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}