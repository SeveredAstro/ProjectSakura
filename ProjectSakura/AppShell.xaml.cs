using ProjectSakura.Views;

namespace ProjectSakura;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(StudyPage), typeof(StudyPage));
        Routing.RegisterRoute(nameof(KanaPage), typeof(KanaPage));
        Routing.RegisterRoute(nameof(VocabularyPage), typeof(VocabularyPage));
        Routing.RegisterRoute(nameof(GrammarPage), typeof(GrammarPage));
        Routing.RegisterRoute(nameof(KanjiPage), typeof(KanjiPage));
        Routing.RegisterRoute(nameof(StatisticsPage), typeof(StatisticsPage));
        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
    }
}