using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class GrammarPage : ContentPage
{
    public GrammarPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}