using MiniPoker.Core.Data;
using MiniPoker.Core.Models;
using MiniPoker.Core.Poker;

namespace MiniPoker.App;

/// <summary>
/// Main entry point for the Mini Poker console application.
/// </summary>
public class Program
{
    private static PokerDbContext _dbContext = null!;
    private static PlayerRepository _playerRepo = null!;
    private static StatisticsService _statsService = null!;
    private static PlayerEntity _currentPlayer = null!;
    private static GameEngine _gameEngine = null!;

    private static readonly string[] BotNames = ["Alice", "Bob", "Charlie", "Diana", "Eve", "Frank"];

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        PrintBanner();

        // Initialize database
        _dbContext = PokerDbContext.CreateDefault();
        _playerRepo = new PlayerRepository(_dbContext);
        _statsService = new StatisticsService(_dbContext);

        // Login / Create player
        await LoginOrRegisterAsync();

        // Main menu loop
        await MainMenuLoopAsync();

        Console.WriteLine("\nThanks for playing Mini Poker! Goodbye! 👋");
    }

    private static void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(@"
  ╔══════════════════════════════════════════╗
  ║           ♠ ♥ MINI POKER ♦ ♣            ║
  ║        Texas Hold'em Console Game        ║
  ╚══════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    private static async Task LoginOrRegisterAsync()
    {
        Console.Write("Enter your player name: ");
        string name = Console.ReadLine()?.Trim() ?? "Player";

        if (string.IsNullOrWhiteSpace(name)) name = "Player";

        _currentPlayer = await _playerRepo.GetOrCreatePlayerAsync(name);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nWelcome, {_currentPlayer.Name}! 💰 Chips: {_currentPlayer.Chips}");
        Console.ResetColor();

        // Check for daily bonus
        if (_currentPlayer.Chips < 100)
        {
            int bonus = await _playerRepo.ClaimDailyBonusAsync(_currentPlayer.Id);
            if (bonus > 0)
            {
                _currentPlayer.Chips += bonus;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"🎁 Low on chips! Here's a bonus of {bonus} chips! New balance: {_currentPlayer.Chips}");
                Console.ResetColor();
            }
        }
    }

    private static async Task MainMenuLoopAsync()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║       MAIN MENU            ║");
            Console.WriteLine("╠════════════════════════════╣");
            Console.WriteLine("║  1. Play Poker             ║");
            Console.WriteLine("║  2. View My Statistics     ║");
            Console.WriteLine("║  3. View Leaderboard       ║");
            Console.WriteLine("║  4. Game History           ║");
            Console.WriteLine("║  5. Claim Bonus Chips      ║");
            Console.WriteLine("║  6. Settings               ║");
            Console.WriteLine("║  0. Exit                   ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.ResetColor();
            Console.Write("\nYour choice: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    await PlayPokerAsync();
                    break;
                case "2":
                    await ShowStatisticsAsync();
                    break;
                case "3":
                    await ShowLeaderboardAsync();
                    break;
                case "4":
                    await ShowGameHistoryAsync();
                    break;
                case "5":
                    await ClaimBonusAsync();
                    break;
                case "6":
                    ShowSettings();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.ResetColor();
                    break;
            }
        }
    }

    private static BotDifficulty _currentDifficulty = BotDifficulty.Medium;
    private static int _botCount = 3;

    private static async Task PlayPokerAsync()
    {
        // Refresh player data
        var refreshed = await _playerRepo.GetPlayerByIdAsync(_currentPlayer.Id);
        if (refreshed != null) _currentPlayer = refreshed;

        if (_currentPlayer.Chips < 20)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Not enough chips to play! Claim a bonus first (option 5).");
            Console.ResetColor();
            return;
        }

        Console.WriteLine($"\n💰 Your chips: {_currentPlayer.Chips}");
        Console.Write($"Number of bots (1-5) [{_botCount}]: ");
        string? input = Console.ReadLine()?.Trim();
        if (int.TryParse(input, out int bots) && bots >= 1 && bots <= 5)
            _botCount = bots;

        // Create game engine
        _gameEngine = new GameEngine();
        _gameEngine.Difficulty = _currentDifficulty;

        // Subscribe to game events
        _gameEngine.OnGameEvent += (_, e) =>
        {
            if (e.Message.Contains("🏆"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (e.Message.Contains("==="))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (e.Message.Contains("Your cards"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            Console.WriteLine($"  {e.Message}");
            Console.ResetColor();
        };

        // Set up human action handler
        _gameEngine.GetHumanAction = GetHumanPlayerAction;

        // Create players
        var players = new List<GamePlayer>
        {
            new(_currentPlayer.Name, _currentPlayer.Chips, false, _currentPlayer.Id)
        };

        var random = new Random();
        var shuffledBotNames = BotNames.OrderBy(_ => random.Next()).Take(_botCount);
        foreach (var botName in shuffledBotNames)
        {
            int botChips = random.Next(500, 1500);
            players.Add(new GamePlayer(botName, botChips, true));
        }

        _gameEngine.SetupGame(players);

        // Play rounds
        bool keepPlaying = true;
        int roundNumber = 0;

        while (keepPlaying)
        {
            roundNumber++;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n{'=',0}{'=',0} ROUND {roundNumber} {'=',0}{'=',0}");
            Console.ResetColor();

            // Show player chips
            Console.WriteLine("\nPlayers:");
            foreach (var p in _gameEngine.Players)
            {
                string marker = p.IsBot ? "🤖" : "👤";
                Console.WriteLine($"  {marker} {p.Name}: {p.Chips} chips");
            }
            Console.WriteLine();

            var result = _gameEngine.PlayRound();

            // Record game in database
            var humanPlayer = players.First(p => !p.IsBot);
            bool humanWon = result.Winners.Any(w => !w.IsBot);
            int chipsAfter = humanPlayer.Chips;
            int chipsDiff = chipsAfter - _currentPlayer.Chips;

            string winningHandName = result.WinningHand?.GetFriendlyName() ?? "Fold";

            await _statsService.RecordGameAsync(
                result.Winners.FirstOrDefault()?.Name ?? "Unknown",
                winningHandName,
                result.PotSize,
                players.Count,
                _currentPlayer.Id
            );

            int handRankValue = result.WinningHand is not null ? (int)result.WinningHand.Rank : 0;

            await _playerRepo.UpdatePlayerAfterGameAsync(
                _currentPlayer.Id,
                humanWon,
                chipsDiff,
                handRankValue
            );

            _currentPlayer.Chips = humanPlayer.Chips;

            // Show round summary
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\n--- Round {roundNumber} Summary ---");
            Console.WriteLine($"Pot: {result.PotSize} chips | Winner: {string.Join(", ", result.Winners.Select(w => w.Name))}");
            Console.WriteLine($"Your chips: {humanPlayer.Chips} ({(chipsDiff >= 0 ? "+" : "")}{chipsDiff})");
            Console.ResetColor();

            // Check if human can continue
            if (humanPlayer.Chips < _gameEngine.BigBlind)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n💔 You don't have enough chips to continue. Go claim a bonus!");
                Console.ResetColor();
                break;
            }

            // Check if bots are still alive
            var aliveBots = _gameEngine.Players.Count(p => p.IsBot && p.Chips > 0);
            if (aliveBots == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n🎉 Congratulations! You've eliminated all bots!");
                Console.ResetColor();
                break;
            }

            Console.Write("\nPlay another round? (y/n): ");
            string? answer = Console.ReadLine()?.Trim().ToLower();
            keepPlaying = answer != "n" && answer != "no";
        }

        // Update final chip count
        await _playerRepo.UpdateChipsAsync(_currentPlayer.Id, _currentPlayer.Chips);
    }

    private static (PlayerAction Action, int RaiseAmount) GetHumanPlayerAction(
        GamePlayer player, int currentBet, int pot)
    {
        int callAmount = currentBet - player.CurrentBet;

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\n  Your turn! Chips: {player.Chips} | Current bet: {currentBet} | Pot: {pot}");

        if (callAmount > 0)
        {
            Console.WriteLine($"  Call amount: {callAmount}");
            Console.WriteLine("  [F]old | [C]all | [R]aise | [A]ll-in");
        }
        else
        {
            Console.WriteLine("  [C]heck | [R]aise | [A]ll-in");
        }
        Console.ResetColor();

        Console.Write("  Your action: ");

        while (true)
        {
            string? input = Console.ReadLine()?.Trim().ToUpper();

            switch (input)
            {
                case "F" when callAmount > 0:
                    return (PlayerAction.Fold, 0);

                case "C":
                    if (callAmount > 0)
                        return (PlayerAction.Call, 0);
                    return (PlayerAction.Check, 0);

                case "R":
                    Console.Write($"  Raise amount (min {Math.Max(10, currentBet)}): ");
                    if (int.TryParse(Console.ReadLine(), out int raiseAmt) && raiseAmt > 0)
                    {
                        return (PlayerAction.Raise, raiseAmt);
                    }
                    Console.Write("  Invalid amount. Your action: ");
                    continue;

                case "A":
                    return (PlayerAction.AllIn, player.Chips);

                default:
                    Console.Write("  Invalid action. Try again: ");
                    continue;
            }
        }
    }

    private static async Task ShowStatisticsAsync()
    {
        var stats = await _statsService.GetPlayerStatsAsync(_currentPlayer.Id);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine("║         📊 YOUR STATISTICS           ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine($"║  Player:        {stats.PlayerName,-20} ║");
        Console.WriteLine($"║  Current Chips: {stats.CurrentChips,-20} ║");
        Console.WriteLine($"║  Games Played:  {stats.TotalGames,-20} ║");
        Console.WriteLine($"║  Games Won:     {stats.GamesWon,-20} ║");
        Console.WriteLine($"║  Win Rate:      {stats.WinRate:F1}%{"",-17} ║");
        Console.WriteLine($"║  Total Won:     {stats.TotalChipsWon,-20} ║");
        Console.WriteLine($"║  Total Lost:    {stats.TotalChipsLost,-20} ║");
        Console.WriteLine($"║  Net Profit:    {stats.NetProfit,-20} ║");
        Console.WriteLine($"║  Best Hand:     {stats.BestHandRank,-20} ║");
        Console.WriteLine($"║  Biggest Pot:   {stats.BiggestPotWon,-20} ║");
        Console.WriteLine($"║  Member Since:  {stats.MemberSince:yyyy-MM-dd,-13} ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.ResetColor();
    }

    private static async Task ShowLeaderboardAsync()
    {
        var leaders = await _playerRepo.GetLeaderboardAsync(10);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║                🏆 LEADERBOARD                       ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");
        Console.WriteLine("║  #   Name              Chips    Won   Win Rate      ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");

        int rank = 1;
        foreach (var player in leaders)
        {
            string medal = rank switch { 1 => "🥇", 2 => "🥈", 3 => "🥉", _ => $" {rank}" };
            Console.WriteLine($"║ {medal}  {player.Name,-16} {player.Chips,7}  {player.GamesWon,5}   {player.WinRate,5:F1}%       ║");
            rank++;
        }

        if (!leaders.Any())
        {
            Console.WriteLine("║     No players yet! Be the first!                   ║");
        }

        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();

        // Show global stats
        var global = await _statsService.GetGlobalStatsAsync();
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"  Total games: {global.TotalGamesPlayed} | Players: {global.TotalPlayers} | Biggest pot ever: {global.BiggestPotEver}");
        Console.ResetColor();
    }

    private static async Task ShowGameHistoryAsync()
    {
        var games = await _statsService.GetRecentGamesAsync(_currentPlayer.Id, 10);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║              📜 RECENT GAME HISTORY                  ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");

        if (!games.Any())
        {
            Console.WriteLine("║   No games played yet!                               ║");
        }
        else
        {
            foreach (var game in games)
            {
                string isYou = game.WinnerName == _currentPlayer.Name ? " ⭐" : "";
                Console.WriteLine($"║  {game.PlayedAt:MM/dd HH:mm} | Winner: {game.WinnerName,-12} | {game.WinningHand,-15} | Pot: {game.PotSize,5}{isYou,-3} ║");
            }
        }

        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    private static async Task ClaimBonusAsync()
    {
        int bonus = await _playerRepo.ClaimDailyBonusAsync(_currentPlayer.Id);
        if (bonus > 0)
        {
            _currentPlayer.Chips += bonus;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n🎁 Bonus claimed! +{bonus} chips. New balance: {_currentPlayer.Chips}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nYou have enough chips (100+). Bonus is only available when low on chips.");
            Console.ResetColor();
        }
    }

    private static void ShowSettings()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n╔════════════════════════════╗");
        Console.WriteLine("║       ⚙️ SETTINGS          ║");
        Console.WriteLine("╠════════════════════════════╣");
        Console.WriteLine("║  1. Bot Difficulty         ║");
        Console.WriteLine("║  2. Number of Bots         ║");
        Console.WriteLine("║  0. Back                   ║");
        Console.WriteLine("╚════════════════════════════╝");
        Console.ResetColor();
        Console.Write("Choice: ");

        string? choice = Console.ReadLine()?.Trim();

        switch (choice)
        {
            case "1":
                Console.WriteLine($"Current difficulty: {_currentDifficulty}");
                Console.WriteLine("[1] Easy  [2] Medium  [3] Hard");
                Console.Write("Choose: ");
                string? d = Console.ReadLine()?.Trim();
                _currentDifficulty = d switch
                {
                    "1" => BotDifficulty.Easy,
                    "2" => BotDifficulty.Medium,
                    "3" => BotDifficulty.Hard,
                    _ => _currentDifficulty
                };
                Console.WriteLine($"Difficulty set to: {_currentDifficulty}");
                break;

            case "2":
                Console.Write($"Number of bots (1-5) [{_botCount}]: ");
                if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= 5)
                    _botCount = n;
                Console.WriteLine($"Bots set to: {_botCount}");
                break;
        }
    }
}
