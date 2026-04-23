using System.Windows.Input;
using MiniPoker.Core.Data;

namespace MiniPoker.Desktop.ViewModels;

public class StatsViewModel : BaseViewModel
{
    public PlayerStats Stats { get; }
    public ICommand BackCommand { get; }

    public StatsViewModel(PlayerStats stats, MainViewModel main)
    {
        Stats = stats;
        BackCommand = new RelayCommand(() => main.ShowMenu());
    }
}
