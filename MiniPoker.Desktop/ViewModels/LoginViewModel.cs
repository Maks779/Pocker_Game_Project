using System.Windows.Input;

namespace MiniPoker.Desktop.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private string _playerName = "";

    public string PlayerName
    {
        get => _playerName;
        set => SetProperty(ref _playerName, value);
    }

    public ICommand LoginCommand { get; }

    public event EventHandler<string>? LoginRequested;

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(
            () => LoginRequested?.Invoke(this, string.IsNullOrWhiteSpace(PlayerName) ? "Player" : PlayerName.Trim()),
            () => true);
    }
}
