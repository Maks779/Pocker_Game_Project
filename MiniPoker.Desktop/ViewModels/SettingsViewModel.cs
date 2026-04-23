using System.Windows.Input;
using MiniPoker.Core.Poker;

namespace MiniPoker.Desktop.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private int _selectedDifficulty = 1;

    public int SelectedDifficulty
    {
        get => _selectedDifficulty;
        set => SetProperty(ref _selectedDifficulty, value);
    }

    public ICommand BackCommand { get; }

    public SettingsViewModel(MainViewModel main)
    {
        BackCommand = new RelayCommand(() => main.ShowMenu());
    }
}
