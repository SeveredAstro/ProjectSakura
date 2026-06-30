using ProjectSakura.ViewModels;

namespace ProjectSakura.Views;

public partial class VocabularyPage : ContentPage
{
    public VocabularyPage()
    {
        InitializeComponent();
        BindingContext = new StudyViewModel();
    }
}