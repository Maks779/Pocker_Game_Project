using System.Windows.Input;
using MiniPoker.Core.Data;
using MiniPoker.Core.Models;

namespace MiniPoker.Desktop.ViewModels;

/// <summary>
/// Main ViewModel handling navigation between views.
/// </summary>
public class MainViewModel : BaseViewModel
{
    private BaseViewModel _currentView = null!;
    private PokerDbContext _dbContext = null!;
    private PlayerRepository _playerRepo = null!;
    private StatisticsService _statsService = null!;
    private PlayerEntity? _currentPlayer;

    public BaseViewModel CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public PlayerEntity? CurrentPlayer
    {
        get => _currentPlayer;
        set { SetProperty(ref _currentPlayer, value); OnPropertyChanged(nameof(PlayerName)); OnPropertyChanged(nameof(PlayerChips)); OnPropertyChanged(nameof(IsLoggedIn)); }
    }

    public string PlayerName => _currentPlayer?.Name ?? "";
    public int PlayerChips => _currentPlayer?.Chips ?? 0;
    public bool IsLoggedIn => _currentPlayer != null;

    public ICommand NavigateToGameCommand { get; }
    public ICommand NavigateToStatsCommand { get; }
    public ICommand NavigateToLeaderboardCommand { get; }
    public ICommand NavigateToHistoryCommand { get; }
    public ICommand NavigateToSettingsCommand { get; }
    public ICommand ClaimBonusCommand { get; }
    public ICommand LogoutCommand { get; }

    public MainViewModel()
    {
        _dbContext = PokerDbContext.CreateDefault();
        _playerRepo = new PlayerRepository(_dbContext);
        _statsService = new StatisticsService(_dbContext);

        NavigateToGameCommand = new RelayCommand(() => ShowGame(), () => IsLoggedIn);
        NavigateToStatsCommand = new RelayCommand(() => ShowStats(), () => IsLoggedIn);
        NavigateToLeaderboardCommand = new RelayCommand(() => ShowLeaderboard(), () => IsLoggedIn);
        NavigateToHistoryCommand = new RelayCommand(() => ShowHistory(), () => IsLoggedIn);
        NavigateToSettingsCommand = new RelayCommand(() => ShowSettings(), () => IsLoggedIn);
        ClaimBonusCommand = new RelayCommand(async () => await ClaimBonusAsync(), () => IsLoggedIn);
        LogoutCommand = new RelayCommand(() => ShowLogin());

        ShowLogin();
    }

    public void ShowLogin()
    {
        CurrentPlayer = null;
        var loginVm = new LoginViewModel();
        loginVm.LoginRequested += async (_, name) => await OnLoginAsync(name);
        CurrentView = loginVm;
    }

    private async Task OnLoginAsync(string name)
    {
        CurrentPlayer = await _playerRepo.GetOrCreatePlayerAsync(name);

        if (_currentPlayer != null && _currentPlayer.Chips < 100)
        {
            int bonus = await _playerRepo.ClaimDailyBonusAsync(_currentPlayer.Id);
            if (bonus > 0)
            {
                _currentPlayer.Chips += bonus;
                OnPropertyChanged(nameof(PlayerChips));
            }
        }

        ShowMenu();
    }

    public void ShowMenu()
    {
        CurrentView = new MenuViewModel(this);
    }

    public void ShowGame()
    {
        if (_currentPlayer == null) return;
        var gameVm = new GameViewModel(_currentPlayer, _playerRepo, _statsService);
        gameVm.GameExited += (_, _) =>
        {
            RefreshPlayer();
            ShowMenu();
        };
        CurrentView = gameVm;
    }

    public async void ShowStats()
    {
        if (_currentPlayer == null) return;
        var stats = await _statsService.GetPlayerStatsAsync(_currentPlayer.Id);
        CurrentView = new StatsViewModel(stats, this);
    }

    public async void ShowLeaderboard()
    {
        var leaders = await _playerRepo.GetLeaderboardAsync(10);
        var global = await _statsService.GetGlobalStatsAsync();
        CurrentView = new LeaderboardViewModel(leaders, global, this);
    }

    public async void ShowHistory()
    {
        if (_currentPlayer == null) return;
        var games = await _statsService.GetRecentGamesAsync(_currentPlayer.Id, 20);
        CurrentView = new HistoryViewModel(games, _currentPlayer.Name, this);
    }

    public void ShowSettings()
    {
        CurrentView = new SettingsViewModel(this);
    }

    private async Task ClaimBonusAsync()
    {
        if (_currentPlayer == null) return;
        int bonus = await _playerRepo.ClaimDailyBonusAsync(_currentPlayer.Id);
        if (bonus > 0)
        {
            _currentPlayer.Chips += bonus;
            OnPropertyChanged(nameof(PlayerChips));
        }
    }

    public async void RefreshPlayer()
    {
        if (_currentPlayer == null) return;
        var refreshed = await _playerRepo.GetPlayerByIdAsync(_currentPlayer.Id);
        if (refreshed != null)
        {
            CurrentPlayer = refreshed;
        }
    }
}
