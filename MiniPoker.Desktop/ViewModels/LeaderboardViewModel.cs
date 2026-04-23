using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniPoker.Core.Data;
using MiniPoker.Core.Models;

namespace MiniPoker.Desktop.ViewModels;

public class LeaderboardViewModel : BaseViewModel
{
    public ObservableCollection<LeaderboardEntry> Entries { get; } = [];
    public GlobalStats GlobalStats { get; }
    public ICommand BackCommand { get; }

    public LeaderboardViewModel(List<PlayerEntity> leaders, GlobalStats globalStats, MainViewModel main)
    {
        GlobalStats = globalStats;
        BackCommand = new RelayCommand(() => main.ShowMenu());

        int rank = 1;
        foreach (var p in leaders)
        {
            string medal = rank switch { 1 => "🥇", 2 => "🥈", 3 => "🥉", _ => $"#{rank}" };
            Entries.Add(new LeaderboardEntry
            {
                Rank = medal,
                Name = p.Name,
                Chips = p.Chips,
                GamesWon = p.GamesWon,
                WinRate = p.WinRate
            });
            rank++;
        }
    }
}

public class LeaderboardEntry
{
    public string Rank { get; set; } = "";
    public string Name { get; set; } = "";
    public int Chips { get; set; }
    public int GamesWon { get; set; }
    public double WinRate { get; set; }
}
