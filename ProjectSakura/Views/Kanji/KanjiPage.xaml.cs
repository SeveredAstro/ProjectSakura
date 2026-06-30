using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class KanjiPage : ContentPage
{
    public KanjiPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}