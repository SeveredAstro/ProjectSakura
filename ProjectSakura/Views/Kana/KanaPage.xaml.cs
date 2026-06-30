using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class KanaPage : ContentPage
{
    public KanaPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}