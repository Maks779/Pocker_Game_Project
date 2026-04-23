using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using MiniPoker.Core.Data;
using MiniPoker.Core.Models;
using MiniPoker.Core.Poker;

namespace MiniPoker.Desktop.ViewModels;

public class GameViewModel : BaseViewModel
{
    private readonly PlayerEntity _player;
    private readonly PlayerRepository _playerRepo;
    private readonly StatisticsService _statsService;
    private GameEngine _engine = null!;
    private TaskCompletionSource<(PlayerAction, int)>? _humanActionTcs;

    private int _botCount = 3;
    private int _roundNumber;
    private bool _isGameActive;
    private bool _isRoundInProgress;
    private bool _isWaitingForAction;
    private string _statusText = "Ready to play!";
    private string _communityCardsText = "";
    private string _playerCardsText = "";
    private string _potText = "0";
    private string _currentBetText = "0";
    private string _playerChipsText = "";
    private int _raiseAmount = 50;
    private int _callAmount;
    private bool _gameSetupVisible = true;
    private string _activePlayerName = "";
    private int _timerSeconds = 10;
    private System.Timers.Timer? _turnTimer;

    public ObservableCollection<string> GameLog { get; } = [];
    public ObservableCollection<PlayerDisplayInfo> PlayerInfos { get; } = [];
    public ObservableCollection<PlayerDisplayInfo> BotPlayerInfos { get; } = [];
    private PlayerDisplayInfo? _humanPlayerInfo;
    public PlayerDisplayInfo? HumanPlayerInfo { get => _humanPlayerInfo; set => SetProperty(ref _humanPlayerInfo, value); }
    public ObservableCollection<CardDisplayInfo> CommunityCardsList { get; } = [];
    public ObservableCollection<CardDisplayInfo> PlayerCardsList { get; } = [];

    public int BotCount { get => _botCount; set => SetProperty(ref _botCount, Math.Clamp(value, 1, 5)); }
    public bool IsGameActive { get => _isGameActive; set { SetProperty(ref _isGameActive, value); OnPropertyChanged(nameof(CanStartRound)); } }
    public bool IsRoundInProgress { get => _isRoundInProgress; set { SetProperty(ref _isRoundInProgress, value); OnPropertyChanged(nameof(CanStartRound)); } }
    public bool IsWaitingForAction { get => _isWaitingForAction; set { SetProperty(ref _isWaitingForAction, value); Application.Current.Dispatcher.BeginInvoke(System.Windows.Input.CommandManager.InvalidateRequerySuggested); } }
    public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
    public string CommunityCardsText { get => _communityCardsText; set => SetProperty(ref _communityCardsText, value); }
    public string PlayerCardsText { get => _playerCardsText; set => SetProperty(ref _playerCardsText, value); }
    public string PotText { get => _potText; set => SetProperty(ref _potText, value); }
    public string CurrentBetText { get => _currentBetText; set => SetProperty(ref _currentBetText, value); }
    public string PlayerChipsText { get => _playerChipsText; set => SetProperty(ref _playerChipsText, value); }
    public int RaiseAmount { get => _raiseAmount; set => SetProperty(ref _raiseAmount, Math.Max(10, value)); }
    public int CallAmount { get => _callAmount; set => SetProperty(ref _callAmount, value); }
    public bool GameSetupVisible { get => _gameSetupVisible; set => SetProperty(ref _gameSetupVisible, value); }
    public string ActivePlayerName { get => _activePlayerName; set => SetProperty(ref _activePlayerName, value); }
    public int TimerSeconds { get => _timerSeconds; set => SetProperty(ref _timerSeconds, value); }
    public bool CanStartRound => IsGameActive && !IsRoundInProgress;

    public BotDifficulty Difficulty { get; set; } = BotDifficulty.Medium;

    public ICommand StartGameCommand { get; }
    public ICommand PlayRoundCommand { get; }
    public ICommand FoldCommand { get; }
    public ICommand CheckCallCommand { get; }
    public ICommand RaiseCommand { get; }
    public ICommand AllInCommand { get; }
    public ICommand ExitCommand { get; }

    public event EventHandler? GameExited;

    public GameViewModel(PlayerEntity player, PlayerRepository playerRepo, StatisticsService statsService)
    {
        _player = player;
        _playerRepo = playerRepo;
        _statsService = statsService;
        PlayerChipsText = player.Chips.ToString();

        StartGameCommand = new RelayCommand(() => StartGame());
        PlayRoundCommand = new RelayCommand(async () => await PlayRoundAsync(), () => CanStartRound);
        FoldCommand = new RelayCommand(() => SubmitAction(PlayerAction.Fold, 0), () => IsWaitingForAction);
        CheckCallCommand = new RelayCommand(() => SubmitAction(CallAmount > 0 ? PlayerAction.Call : PlayerAction.Check, 0), () => IsWaitingForAction);
        RaiseCommand = new RelayCommand(() => SubmitAction(PlayerAction.Raise, RaiseAmount), () => IsWaitingForAction);
        AllInCommand = new RelayCommand(() => SubmitAction(PlayerAction.AllIn, 0), () => IsWaitingForAction);
        ExitCommand = new RelayCommand(() => ExitGame());
    }

    private void StartGame()
    {
        GameSetupVisible = false;
        _engine = new GameEngine();
        _engine.Difficulty = Difficulty;

        _engine.OnGameEvent += (_, e) =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                GameLog.Add(e.Message);
                // Auto-scroll by keeping last items
                if (GameLog.Count > 200) GameLog.RemoveAt(0);
            });
        };

        _engine.GetHumanAction = GetHumanActionAsync;

        // Track active player for UI highlighting
        _engine.OnPlayerTurnStart = (player) =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                ActivePlayerName = player.Name;
                // Update community cards display during bot turns too
                CommunityCardsText = string.Join("  ", _engine.CommunityCards.Select(c => c.ToString()));
                CommunityCardsList.Clear();
                foreach (var c in _engine.CommunityCards)
                    CommunityCardsList.Add(new CardDisplayInfo(c.ToString()));
                PotText = _engine.Pot.ToString();
                UpdatePlayerInfos();
            });
        };

        var players = new List<GamePlayer>
        {
            new(_player.Name, _player.Chips, false, _player.Id)
        };

        string[] botNames = ["Alice", "Bob", "Charlie", "Diana", "Eve", "Frank"];
        var rng = new Random();
        foreach (var name in botNames.OrderBy(_ => rng.Next()).Take(BotCount))
        {
            players.Add(new GamePlayer(name, rng.Next(500, 1500), true));
        }

        _engine.SetupGame(players);
        IsGameActive = true;
        _roundNumber = 0;
        StatusText = "Game started! Click 'Deal' to play a round.";
        UpdatePlayerInfos();

        GameLog.Clear();
        GameLog.Add($"🎮 Game started with {players.Count} players!");
    }

    private async Task PlayRoundAsync()
    {
        if (_engine == null) return;

        IsRoundInProgress = true;
        _roundNumber++;
        StatusText = $"Round {_roundNumber} in progress...";
        CommunityCardsText = "";
        PlayerCardsText = "";

        GameLog.Add($"\n═══ ROUND {_roundNumber} ═══");

        // Play round on background thread to not block UI
        var result = await Task.Run(() => _engine.PlayRound());

        // Update UI
        Application.Current.Dispatcher.Invoke(() =>
        {
            UpdatePlayerInfos();
            PotText = result.PotSize.ToString();

            var humanPlayer = _engine.Players.FirstOrDefault(p => !p.IsBot);
            if (humanPlayer != null)
            {
                PlayerChipsText = humanPlayer.Chips.ToString();
                int chipsDiff = humanPlayer.Chips - _player.Chips;

                if (result.Winners.Any(w => !w.IsBot))
                    StatusText = $"🏆 You won {result.PotSize} chips! ({(chipsDiff >= 0 ? "+" : "")}{chipsDiff} total)";
                else
                    StatusText = $"Round over. {result.Winners.FirstOrDefault()?.Name} wins. ({(chipsDiff >= 0 ? "+" : "")}{chipsDiff})";
            }

            // Record to database
            _ = RecordGameAsync(result);

            IsRoundInProgress = false;
            IsWaitingForAction = false;

            // Check if can continue
            if (humanPlayer != null && humanPlayer.Chips < _engine.BigBlind)
            {
                StatusText = "💔 Not enough chips! Claim a bonus from the menu.";
                IsGameActive = false;
            }

            if (_engine.Players.Count(p => p.IsBot && p.Chips > 0) == 0)
            {
                StatusText = "🎉 You eliminated all bots! You win!";
                IsGameActive = false;
            }
        });
    }

    private (PlayerAction, int) GetHumanActionAsync(GamePlayer player, int currentBet, int pot)
    {
        // Update UI on dispatcher thread
        Application.Current.Dispatcher.Invoke(() =>
        {
            CallAmount = currentBet - player.CurrentBet;
            PotText = pot.ToString();
            CurrentBetText = currentBet.ToString();
            PlayerCardsText = string.Join("  ", player.HoleCards.Select(c => c.ToString()));
            CommunityCardsText = string.Join("  ", _engine.CommunityCards.Select(c => c.ToString()));
            UpdateCardCollections(player);
            PlayerChipsText = player.Chips.ToString();
            IsWaitingForAction = true;
            StatusText = CallAmount > 0
                ? $"Your turn! Call {CallAmount} or Raise?"
                : "Your turn! Check or Raise?";
            UpdatePlayerInfos();
        });

        // Start 10-second timer
        TimerSeconds = 10;
        _turnTimer = new System.Timers.Timer(1000);
        _turnTimer.Elapsed += (_, _) =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                TimerSeconds--;
                if (TimerSeconds <= 0)
                {
                    _turnTimer?.Stop();
                    // Auto-fold on timeout
                    int ca = currentBet - player.CurrentBet;
                    if (ca > 0)
                        _humanActionTcs?.TrySetResult((PlayerAction.Fold, 0));
                    else
                        _humanActionTcs?.TrySetResult((PlayerAction.Check, 0));
                }
            });
        };
        _turnTimer.Start();

        // Wait for human input
        _humanActionTcs = new TaskCompletionSource<(PlayerAction, int)>();
        var result = _humanActionTcs.Task.GetAwaiter().GetResult();

        _turnTimer?.Stop();
        _turnTimer?.Dispose();
        _turnTimer = null;

        Application.Current.Dispatcher.Invoke(() =>
        {
            IsWaitingForAction = false;
            ActivePlayerName = "";
        });
        return result;
    }

    private void SubmitAction(PlayerAction action, int amount)
    {
        _humanActionTcs?.TrySetResult((action, amount));
    }

    private void UpdatePlayerInfos()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            PlayerInfos.Clear();
            if (_engine == null) return;

            BotPlayerInfos.Clear();
            int idx = 0;
            foreach (var p in _engine.Players)
            {
                string status = p.HasFolded ? "FOLD" : p.IsAllIn ? "ALL-IN" : p.Chips <= 0 ? "OUT" : "Active";
                string icon = p.IsBot ? "🤖" : "👤";
                bool isActive = p.Name == _activePlayerName;
                var info = new PlayerDisplayInfo
                {
                    Name = $"{icon} {p.Name}",
                    Chips = p.Chips,
                    Status = status,
                    IsHuman = !p.IsBot,
                    IsFolded = p.HasFolded,
                    IsActive = isActive,
                    SeatIndex = idx++,
                    Card1 = p.HoleCards.Count > 0 && !p.IsBot ? p.HoleCards[0].ToString() : "",
                    Card2 = p.HoleCards.Count > 1 && !p.IsBot ? p.HoleCards[1].ToString() : "",
                    ShowCards = !p.IsBot && p.HoleCards.Count > 0
                };
                PlayerInfos.Add(info);

                if (p.IsBot)
                    BotPlayerInfos.Add(info);
                else
                    HumanPlayerInfo = info;
            }
        });
    }

    private void UpdateCardCollections(GamePlayer player)
    {
        CommunityCardsList.Clear();
        foreach (var c in _engine.CommunityCards)
            CommunityCardsList.Add(new CardDisplayInfo(c.ToString()));

        PlayerCardsList.Clear();
        foreach (var c in player.HoleCards)
            PlayerCardsList.Add(new CardDisplayInfo(c.ToString()));
    }

    private async Task RecordGameAsync(RoundResult result)
    {
        var humanPlayer = _engine.Players.FirstOrDefault(p => !p.IsBot);
        if (humanPlayer == null) return;

        bool humanWon = result.Winners.Any(w => !w.IsBot);
        int chipsDiff = humanPlayer.Chips - _player.Chips;
        string winningHandName = result.WinningHand?.GetFriendlyName() ?? "Fold";
        int handRankValue = result.WinningHand != null ? (int)result.WinningHand.Rank : 0;

        await _statsService.RecordGameAsync(
            result.Winners.FirstOrDefault()?.Name ?? "Unknown",
            winningHandName, result.PotSize, _engine.Players.Count, _player.Id);

        await _playerRepo.UpdatePlayerAfterGameAsync(_player.Id, humanWon, chipsDiff, handRankValue);
        await _playerRepo.UpdateChipsAsync(_player.Id, humanPlayer.Chips);
    }

    private void ExitGame()
    {
        if (_engine != null)
        {
            var humanPlayer = _engine.Players.FirstOrDefault(p => !p.IsBot);
            if (humanPlayer != null)
            {
                _ = _playerRepo.UpdateChipsAsync(_player.Id, humanPlayer.Chips);
            }
        }
        GameExited?.Invoke(this, EventArgs.Empty);
    }
}

public class PlayerDisplayInfo
{
    public string Name { get; set; } = "";
    public int Chips { get; set; }
    public string Status { get; set; } = "";
    public bool IsHuman { get; set; }
    public bool IsFolded { get; set; }
    public bool IsActive { get; set; }
    public string Card1 { get; set; } = "";
    public string Card2 { get; set; } = "";
    public bool ShowCards { get; set; }
    public int SeatIndex { get; set; }
}

public class CardDisplayInfo
{
    public string Text { get; set; } = "";
    public bool IsRed { get; set; }

    public CardDisplayInfo(string text)
    {
        Text = text;
        IsRed = text.Contains("♥") || text.Contains("♦");
    }
}
