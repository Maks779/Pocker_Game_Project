using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniPoker.Core.Models;

namespace MiniPoker.Desktop.ViewModels;

public class HistoryViewModel : BaseViewModel
{
    public ObservableCollection<HistoryEntry> Entries { get; } = [];
    public ICommand BackCommand { get; }

    public HistoryViewModel(List<GameRecord> games, string playerName, MainViewModel main)
    {
        BackCommand = new RelayCommand(() => main.ShowMenu());

        foreach (var g in games)
        {
            Entries.Add(new HistoryEntry
            {
                Date = g.PlayedAt.ToString("MM/dd HH:mm"),
                Winner = g.WinnerName,
                Hand = g.WinningHand,
                Pot = g.PotSize,
                IsYourWin = g.WinnerName == playerName
            });
        }
    }
}

public class HistoryEntry
{
    public string Date { get; set; } = "";
    public string Winner { get; set; } = "";
    public string Hand { get; set; } = "";
    public int Pot { get; set; }
    public bool IsYourWin { get; set; }
}
