# ♠ Mini Poker - Texas Hold'em Desktop Game

A WPF desktop Texas Hold'em poker game built with .NET/C# featuring bot opponents, virtual currency, statistics tracking, and a modern dark-themed UI.

## 📋 Project Overview

**Mini Poker** is a laboratory project for the *Programming Languages 1* course. It implements a fully playable Texas Hold'em poker game with AI bot opponents, persistent player profiles, game statistics, and a virtual currency system.

## 🏗️ Architecture

The solution follows a clean layered architecture with three projects:

```
MiniPoker.slnx
├── MiniPoker.Core/          # Core library - game logic, data access, models
│   ├── Models/              # Data models (Card, Deck, Player, GameRecord, etc.)
│   ├── Poker/               # Game engine, hand evaluator, bot AI strategy
│   └── Data/                # EF Core DbContext, repositories, statistics service
├── MiniPoker.Desktop/       # WPF Desktop application - modern UI
│   ├── ViewModels/          # MVVM ViewModels (Game, Login, Stats, etc.)
│   └── Views/               # XAML Views with dark poker-themed design
└── MiniPoker.Tests/         # Unit tests (xUnit)
    ├── HandEvaluatorTests.cs
    ├── DeckTests.cs
    ├── GameEngineTests.cs
    └── PlayerRepositoryTests.cs
```

### Technology Stack
- **.NET 10 / C#** - Core platform
- **WPF** - Desktop UI framework with MVVM pattern
- **Entity Framework Core** with **SQLite** - Persistent data storage
- **xUnit** - Unit testing framework
- **EF Core InMemory** - For test database isolation

## ✨ Features

- **Texas Hold'em Poker** - Full game flow: Pre-flop → Flop → Turn → River → Showdown
- **Modern Dark UI** - Poker-themed desktop interface with green table, visual cards, and player seats
- **Bot Opponents** - 1-5 AI bots with configurable difficulty (Easy/Medium/Hard) and thinking delays
- **Hand Evaluation** - Correct recognition of all poker hands (Royal Flush to High Card)
- **Visual Cards** - Realistic card rendering with red/black suits and white card backgrounds
- **Player Seats** - Bots arranged in arc around the table, human player at the bottom
- **Turn Timer** - 10-second countdown with auto-fold on timeout
- **Active Player Highlight** - Gold border indicates whose turn it is
- **Virtual Currency** - Chip-based economy with starting balance and bonus system
- **Statistics Tracking** - Win rate, net profit, best hand, biggest pot, game history
- **Leaderboard** - Ranking system across all player profiles
- **Persistent Storage** - SQLite database stores player profiles and game history

## 🚀 How to Run

### Prerequisites
- .NET 10 SDK

### Build & Run
```bash
# Build the solution
dotnet build MiniPoker.slnx

# Run the desktop game
dotnet run --project MiniPoker.Desktop

# Run tests
dotnet test MiniPoker.Tests
```

## 🎮 How to Play

1. **Start the game** and enter your player name
2. **Choose "Play Poker"** from the main menu
3. **Select number of bots** (1-5) and start the game
4. Click **"Deal"** to start a round
5. During your turn (10 second timer), choose an action:
   - **Fold** - Give up the current hand
   - **Check/Call** - Match the current bet or pass
   - **Raise** - Increase the bet
   - **All-in** - Bet all your chips
6. After each round, click "Deal" again or exit to menu
7. **View statistics**, **leaderboard**, and **game history** from the main menu

## 🧪 Testing

The project includes **50 unit tests** covering:
- **Hand Evaluator** - All 10 poker hand types + edge cases (17 tests)
- **Deck** - Card dealing, shuffling, uniqueness (9 tests)
- **Game Engine** - Round flow, betting, events, player actions (14 tests)
- **Player Repository** - CRUD operations, bonuses, leaderboard (10 tests)

## 📁 Key C# Features Used

- Records and record types (`Card`, `HandEvaluation`)
- Pattern matching (switch expressions)
- LINQ queries
- Async/await
- Events and delegates
- Generics and collection expressions
- Entity Framework Core with code-first approach
- WPF with MVVM architecture
- Data binding and value converters
- Dependency injection via constructor
- Tuple return types

## 👥 Authors

Programming Languages 1 - Laboratory Project

## 📄 License

This project is created for educational purposes.
