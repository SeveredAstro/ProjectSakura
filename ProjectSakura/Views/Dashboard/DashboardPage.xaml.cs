using ProjectSakura.Views;

namespace ProjectSakura.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    private async void Study_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(StudyPage));
    }

    private async void Kana_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(KanaPage));
    }

    private async void Vocabulary_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(VocabularyPage));
    }

    private async void Grammar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(GrammarPage));
    }

    private async void Kanji_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(KanjiPage));
    }

    private async void Statistics_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(StatisticsPage));
    }

    private async void Settings_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }

    private async void About_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }
}