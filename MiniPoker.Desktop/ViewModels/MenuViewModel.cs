using System.Windows.Input;

namespace MiniPoker.Desktop.ViewModels;

public class MenuViewModel : BaseViewModel
{
    public MainViewModel Main { get; }

    public ICommand PlayCommand { get; }
    public ICommand StatsCommand { get; }
    public ICommand LeaderboardCommand { get; }
    public ICommand HistoryCommand { get; }
    public ICommand SettingsCommand { get; }
    public ICommand LogoutCommand { get; }

    public MenuViewModel(MainViewModel main)
    {
        Main = main;
        PlayCommand = new RelayCommand(() => Main.ShowGame());
        StatsCommand = new RelayCommand(() => Main.ShowStats());
        LeaderboardCommand = new RelayCommand(() => Main.ShowLeaderboard());
        HistoryCommand = new RelayCommand(() => Main.ShowHistory());
        SettingsCommand = new RelayCommand(() => Main.ShowSettings());
        LogoutCommand = new RelayCommand(() => Main.ShowLogin());
    }
}
