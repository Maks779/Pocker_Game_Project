# ♠ Mini Poker - Texas Hold'em Console Game

A console-based Texas Hold'em poker game built with .NET/C# featuring bot opponents, virtual currency, and statistics tracking.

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
├── MiniPoker.App/           # Console application - user interface
│   └── Program.cs           # Main entry point with console UI
└── MiniPoker.Tests/         # Unit tests (xUnit)
    ├── HandEvaluatorTests.cs
    ├── DeckTests.cs
    ├── GameEngineTests.cs
    └── PlayerRepositoryTests.cs
```

### Technology Stack
- **.NET 10 / C#** - Core platform
- **Entity Framework Core** with **SQLite** - Persistent data storage
- **xUnit** - Unit testing framework
- **EF Core InMemory** - For test database isolation

## ✨ Features

- **Texas Hold'em Poker** - Full game flow: Pre-flop → Flop → Turn → River → Showdown
- **Bot Opponents** - 1-5 AI bots with configurable difficulty (Easy/Medium/Hard)
- **Hand Evaluation** - Correct recognition of all poker hands (Royal Flush to High Card)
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

# Run the game
dotnet run --project MiniPoker.App

# Run tests
dotnet test MiniPoker.Tests
```

## 🎮 How to Play

1. **Start the game** and enter your player name
2. **Choose "Play Poker"** from the main menu
3. **Select number of bots** (1-5)
4. During your turn, choose an action:
   - `[F]old` - Give up the current hand
   - `[C]all/Check` - Match the current bet or pass
   - `[R]aise` - Increase the bet
   - `[A]ll-in` - Bet all your chips
5. After each round, choose to continue or return to menu
6. **View statistics**, **leaderboard**, and **game history** from the main menu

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
- Dependency injection via constructor
- Tuple return types

## 👥 Authors

Programming Languages 1 - Laboratory Project

## 📄 License

This project is created for educational purposes.
