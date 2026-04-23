using MiniPoker.Core.Models;

namespace MiniPoker.Core.Poker;

/// <summary>
/// Event args for game events that the UI can subscribe to.
/// </summary>
public class GameEventArgs : EventArgs
{
    public string Message { get; }
    public GameEventArgs(string message) => Message = message;
}

/// <summary>
/// Represents the current phase of a poker round.
/// </summary>
public enum GamePhase
{
    PreFlop,
    Flop,
    Turn,
    River,
    Showdown
}

/// <summary>
/// Texas Hold'em poker game engine.
/// Manages the full lifecycle of poker rounds including dealing, betting, and showdown.
/// </summary>
public class GameEngine
{
    private readonly BotStrategy _botStrategy;
    private readonly Random _random;

    public List<GamePlayer> Players { get; private set; } = [];
    public List<Card> CommunityCards { get; private set; } = [];
    public Deck Deck { get; private set; }
    public int Pot { get; private set; }
    public int CurrentBet { get; private set; }
    public int SmallBlind { get; set; } = 10;
    public int BigBlind { get; set; } = 20;
    public int DealerIndex { get; private set; }
    public GamePhase CurrentPhase { get; private set; }
    public BotDifficulty Difficulty { get; set; } = BotDifficulty.Medium;

    /// <summary>
    /// Event fired when notable game events occur (for UI).
    /// </summary>
    public event EventHandler<GameEventArgs>? OnGameEvent;

    /// <summary>
    /// Delegate for getting human player input during betting.
    /// Returns (action, raiseAmount).
    /// </summary>
    public Func<GamePlayer, int, int, (PlayerAction Action, int RaiseAmount)>? GetHumanAction { get; set; }

    /// <summary>
    /// Called before each player's turn. Can be used to add delays or UI updates.
    /// Parameter: (player, isBot)
    /// </summary>
    public Action<GamePlayer>? OnPlayerTurnStart { get; set; }

    public GameEngine(Random? random = null)
    {
        _random = random ?? new Random();
        _botStrategy = new BotStrategy(_random);
        Deck = new Deck(_random);
    }

    /// <summary>
    /// Sets up a new game with given players.
    /// </summary>
    public void SetupGame(List<GamePlayer> players)
    {
        if (players.Count < 2)
            throw new ArgumentException("Need at least 2 players to play poker.");

        Players = players;
        DealerIndex = _random.Next(players.Count);
    }

    /// <summary>
    /// Plays a complete round of Texas Hold'em.
    /// Returns the winner(s) and their hand evaluation.
    /// </summary>
    public RoundResult PlayRound()
    {
        // Reset for new round
        Pot = 0;
        CurrentBet = 0;
        CommunityCards.Clear();
        Deck.Reset();

        foreach (var player in Players)
        {
            player.ResetForNewRound();
        }

        // Remove players with no chips
        var activePlayers = Players.Where(p => p.Chips > 0).ToList();
        if (activePlayers.Count < 2)
        {
            RaiseEvent("Not enough players with chips to continue!");
            return new RoundResult
            {
                Winners = [],
                WinningHand = null,
                PotSize = 0,
                Phase = GamePhase.PreFlop
            };
        }

        // Move dealer button
        DealerIndex = (DealerIndex + 1) % Players.Count;
        while (Players[DealerIndex].Chips <= 0)
            DealerIndex = (DealerIndex + 1) % Players.Count;

        RaiseEvent($"--- New Round --- Dealer: {Players[DealerIndex].Name}");

        // Post blinds
        PostBlinds();

        // Deal hole cards
        DealHoleCards();

        // Pre-flop betting
        CurrentPhase = GamePhase.PreFlop;
        RaiseEvent("=== Pre-Flop ===");
        if (!BettingRound(GetStartingBettorIndex()))
            return CreateFoldResult();

        // Flop
        CurrentPhase = GamePhase.Flop;
        DealCommunityCards(3);
        RaiseEvent($"=== Flop: {FormatCards(CommunityCards)} ===");
        if (!BettingRound(GetPostFlopStartIndex()))
            return CreateFoldResult();

        // Turn
        CurrentPhase = GamePhase.Turn;
        DealCommunityCards(1);
        RaiseEvent($"=== Turn: {FormatCards(CommunityCards)} ===");
        if (!BettingRound(GetPostFlopStartIndex()))
            return CreateFoldResult();

        // River
        CurrentPhase = GamePhase.River;
        DealCommunityCards(1);
        RaiseEvent($"=== River: {FormatCards(CommunityCards)} ===");
        if (!BettingRound(GetPostFlopStartIndex()))
            return CreateFoldResult();

        // Showdown
        CurrentPhase = GamePhase.Showdown;
        return Showdown();
    }

    private void PostBlinds()
    {
        int sbIndex = GetNextActivePlayer(DealerIndex);
        int bbIndex = GetNextActivePlayer(sbIndex);

        var sbPlayer = Players[sbIndex];
        var bbPlayer = Players[bbIndex];

        int sbAmount = sbPlayer.PlaceBet(SmallBlind);
        Pot += sbAmount;
        RaiseEvent($"{sbPlayer.Name} posts small blind: {sbAmount} chips");

        int bbAmount = bbPlayer.PlaceBet(BigBlind);
        Pot += bbAmount;
        CurrentBet = BigBlind;
        RaiseEvent($"{bbPlayer.Name} posts big blind: {bbAmount} chips");
    }

    private void DealHoleCards()
    {
        foreach (var player in Players.Where(p => p.Chips > 0 || p.IsAllIn))
        {
            player.HoleCards.AddRange(Deck.Deal(2));

            if (!player.IsBot)
            {
                RaiseEvent($"Your cards: {FormatCards(player.HoleCards)}");
            }
        }
    }

    private void DealCommunityCards(int count)
    {
        // Burn one card
        Deck.Deal();
        CommunityCards.AddRange(Deck.Deal(count));
    }

    /// <summary>
    /// Runs a betting round. Returns false if only one player remains (others folded).
    /// </summary>
    private bool BettingRound(int startIndex)
    {
        var activePlayers = Players.Where(p => !p.HasFolded && (p.Chips > 0 || p.IsAllIn)).ToList();
        if (activePlayers.Count <= 1) return false;

        // Reset current bets for new betting round (except pre-flop which has blinds)
        if (CurrentPhase != GamePhase.PreFlop)
        {
            CurrentBet = 0;
            foreach (var p in Players) p.CurrentBet = 0;
        }

        int currentIndex = startIndex;
        int lastRaiserIndex = -1;
        int playersActed = 0;
        int totalActive = activePlayers.Count(p => !p.IsAllIn);

        if (totalActive <= 1) return true; // Only all-in players, skip betting

        while (true)
        {
            var player = Players[currentIndex];

            // Skip folded, all-in, or zero-chip players
            if (player.HasFolded || player.IsAllIn || (player.Chips <= 0 && !player.IsAllIn))
            {
                currentIndex = GetNextActivePlayer(currentIndex);
                if (currentIndex == lastRaiserIndex || playersActed >= totalActive * 2 + Players.Count)
                    break;
                continue;
            }

            // Notify UI about whose turn it is
            OnPlayerTurnStart?.Invoke(player);

            // Get action
            PlayerAction action;
            int raiseAmount = 0;
            int callAmount = CurrentBet - player.CurrentBet;

            if (player.IsBot)
            {
                // Add delay for bots to simulate thinking (1-3 seconds)
                Thread.Sleep(_random.Next(1000, 3000));
                (action, raiseAmount) = _botStrategy.Decide(player, CommunityCards, CurrentBet, Pot, Difficulty);
            }
            else
            {
                if (GetHumanAction is null)
                    throw new InvalidOperationException("Human action handler not set.");
                (action, raiseAmount) = GetHumanAction(player, CurrentBet, Pot);
            }

            // Execute action
            ExecuteAction(player, action, raiseAmount, ref lastRaiserIndex, currentIndex);
            playersActed++;

            // Check if round should end
            var stillActive = Players.Where(p => !p.HasFolded && !p.IsAllIn && p.Chips > 0).ToList();

            if (stillActive.Count <= 1)
                break;

            // If no one raised and everyone has acted, end the round
            if (lastRaiserIndex == -1 && playersActed >= stillActive.Count)
                break;

            currentIndex = GetNextActivePlayer(currentIndex);

            // If we've come back to the last raiser, everyone has called
            if (lastRaiserIndex != -1 && currentIndex == lastRaiserIndex)
                break;

            // All active players have matched the current bet
            if (stillActive.All(p => p.CurrentBet >= CurrentBet) && playersActed >= stillActive.Count)
                break;

            // Safety check - prevent infinite loops
            if (playersActed > Players.Count * 6)
                break;
        }

        var remaining = Players.Count(p => !p.HasFolded);
        return remaining > 1;
    }

    private void ExecuteAction(GamePlayer player, PlayerAction action, int raiseAmount, ref int lastRaiserIndex, int currentIndex)
    {
        int callAmount = CurrentBet - player.CurrentBet;

        switch (action)
        {
            case PlayerAction.Fold:
                player.HasFolded = true;
                RaiseEvent($"{player.Name} folds.");
                break;

            case PlayerAction.Check:
                if (callAmount > 0)
                {
                    // Can't check, must call or fold - auto-call
                    int bet = player.PlaceBet(callAmount);
                    Pot += bet;
                    RaiseEvent($"{player.Name} calls {bet} chips.");
                }
                else
                {
                    RaiseEvent($"{player.Name} checks.");
                }
                break;

            case PlayerAction.Call:
                if (callAmount > 0)
                {
                    int bet = player.PlaceBet(callAmount);
                    Pot += bet;
                    RaiseEvent($"{player.Name} calls {bet} chips.");
                }
                else
                {
                    RaiseEvent($"{player.Name} checks.");
                }
                break;

            case PlayerAction.Raise:
                int totalRaise = callAmount + raiseAmount;
                int actualBet = player.PlaceBet(totalRaise);
                Pot += actualBet;
                CurrentBet = player.CurrentBet;
                lastRaiserIndex = currentIndex;
                RaiseEvent($"{player.Name} raises to {CurrentBet} chips (pot: {Pot}).");
                break;

            case PlayerAction.AllIn:
                int allInBet = player.PlaceBet(player.Chips);
                Pot += allInBet;
                if (player.CurrentBet > CurrentBet)
                {
                    CurrentBet = player.CurrentBet;
                    lastRaiserIndex = currentIndex;
                }
                RaiseEvent($"{player.Name} goes ALL-IN with {allInBet} chips!");
                break;
        }
    }

    private RoundResult Showdown()
    {
        RaiseEvent("=== SHOWDOWN ===");

        var activePlayers = Players.Where(p => !p.HasFolded).ToList();
        var playerHands = new List<(GamePlayer Player, HandEvaluation Hand)>();

        foreach (var player in activePlayers)
        {
            var allCards = new List<Card>(player.HoleCards);
            allCards.AddRange(CommunityCards);

            var evaluation = HandEvaluator.Evaluate(allCards);
            playerHands.Add((player, evaluation));

            RaiseEvent($"{player.Name}: {FormatCards(player.HoleCards)} -> {evaluation.GetFriendlyName()} ({evaluation.Description})");
        }

        var winners = HandEvaluator.DetermineWinners(playerHands);
        int winShare = Pot / winners.Count;

        foreach (var (winner, hand) in winners)
        {
            winner.Chips += winShare;
            RaiseEvent($"🏆 {winner.Name} wins {winShare} chips with {hand.GetFriendlyName()}!");
        }

        return new RoundResult
        {
            Winners = winners.Select(w => w.Player).ToList(),
            WinningHand = winners.FirstOrDefault().Hand,
            PotSize = Pot,
            Phase = GamePhase.Showdown,
            AllPlayerHands = playerHands
        };
    }

    private RoundResult CreateFoldResult()
    {
        var winner = Players.First(p => !p.HasFolded);
        winner.Chips += Pot;

        RaiseEvent($"🏆 {winner.Name} wins {Pot} chips (all others folded)!");

        return new RoundResult
        {
            Winners = [winner],
            WinningHand = null,
            PotSize = Pot,
            Phase = CurrentPhase
        };
    }

    private int GetNextActivePlayer(int currentIndex)
    {
        int next = (currentIndex + 1) % Players.Count;
        int attempts = 0;
        while (attempts < Players.Count)
        {
            if (!Players[next].HasFolded && (Players[next].Chips > 0 || Players[next].IsAllIn))
                return next;
            next = (next + 1) % Players.Count;
            attempts++;
        }
        return currentIndex;
    }

    private int GetStartingBettorIndex()
    {
        // Pre-flop: player after big blind
        int sbIndex = GetNextActivePlayer(DealerIndex);
        int bbIndex = GetNextActivePlayer(sbIndex);
        return GetNextActivePlayer(bbIndex);
    }

    private int GetPostFlopStartIndex()
    {
        // Post-flop: first active player after dealer
        return GetNextActivePlayer(DealerIndex);
    }

    private void RaiseEvent(string message)
    {
        OnGameEvent?.Invoke(this, new GameEventArgs(message));
    }

    private static string FormatCards(List<Card> cards) =>
        string.Join(" ", cards.Select(c => c.ToString()));
}

/// <summary>
/// Result of a completed round.
/// </summary>
public class RoundResult
{
    public List<GamePlayer> Winners { get; init; } = [];
    public HandEvaluation? WinningHand { get; init; }
    public int PotSize { get; init; }
    public GamePhase Phase { get; init; }
    public List<(GamePlayer Player, HandEvaluation Hand)> AllPlayerHands { get; init; } = [];
}
