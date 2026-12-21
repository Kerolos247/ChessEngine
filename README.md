 # ♟️ Grandmaster Desktop — WPF Chess Engine & Multiplayer Client

![.NET 9](https://img.shields.io/badge/.NET%209-WPF-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)
![MVVM](https://img.shields.io/badge/Architecture-CommunityToolkit.Mvvm-0078D4?style=for-the-badge)
![SignalR](https://img.shields.io/badge/Real--Time-SignalR-FF6C63?style=for-the-badge)
![Stockfish](https://img.shields.io/badge/Engine-Stockfish%20UCI-2E2E4D?style=for-the-badge)

A modern Windows desktop chess application built with **.NET 9 WPF** and **C#**, combining a custom search-based chess AI engine, **Stockfish UCI** integration, interactive tactical puzzles, and real-time online multiplayer powered by **SignalR** — structured cleanly using the **MVVM** architectural pattern.

🎥 **[Watch AI Coach Mode Demo](https://drive.google.com/file/d/1Z9jmP-ohFq7QN2xMa-0PdEneo0VJZEGT/view?usp=drive_link)**
🧩 **[Watch Interactive Puzzles Demo](https://drive.google.com/file/d/1MICBsU2FuzDIZeCoUNxPLQfyqD6FPnrW/view?usp=drive_link)**
🌐 **[Watch Real-Time Gameplay Demo](https://drive.google.com/file/d/1awvxAaUxd_51NbyxgjyDpj03w9swuWXf/view?usp=drive_link)**


---

## ✨ Key Features

### 🧠 Custom AI Engine & Stockfish UCI
- **Custom C# Search Engine (`ChessAiEngine`):**
  - Minimax with **Alpha-Beta Pruning** and iterative deepening under a search clock.
  - **Quiescence Search** to avoid horizon-effect tactical blunders.
  - **Static Exchange Evaluation (SEE)** and hanging-piece penalties.
  - **Transposition Table**, **Killer Moves**, and **History Heuristic** move ordering.
  - **Tapered Piece-Square Tables (PST)** interpolating middlegame and endgame evaluations.
- **Hybrid AI & Stockfish UCI (`AIService` / `StockfishEngine`):**
  - Blends the custom engine with Stockfish UCI across multiple difficulty tiers (**Beginner**, **Intermediate**, **Candidate Master**, **Grandmaster**).
  - **Coach Mode:** Plays an adaptive coach opponent, renders a smooth animated **Live Evaluation Bar** (depth-16 Stockfish analysis), and provides on-demand **Grandmaster Hint Arrows**.
- **Client-Side Rules & Validation:** Complete legal move validation, check/checkmate/draw detection, and FEN serialization via `ChessDotNet` and `ChessRules`.

### 🎮 Game Modes
- **Play vs. Bot:** Challenge the AI across 4 difficulty levels with customizable time controls and board themes.
- **Coach Mode:** Practice with live position evaluation and visual AI move hint arrows.
- **Local 2-Player Offline:** Pass-and-play matches with **Bullet** (1, 2 min), **Blitz** (3, 5 min), **Rapid** (10, 15, 30 min), and **Classical** (60, 90 min) clocks.
- **Online Multiplayer Rooms:** Create a private match room with a shareable 6-character code (White) or join a friend's room (Black) for real-time SignalR gameplay.
- **Interactive Chess Puzzles:** Fetch unsolved tactical puzzles from the backend, watch the opponent's setup move, play the winning sequence with instant feedback and visual hints, and track solved puzzles in your profile.

### 🎨 Gameplay Experience
- **Pawn Promotion Dialog:** Modal piece-selection dialog (`Queen`, `Rook`, `Bishop`, `Knight`) on pawn promotion.
- **Undo / Redo Move History:** Stack-based move history (`ChessHistoryManager`) with board state and capture restoration.
- **Visual & Audio Polish:** Captured pieces panels, check/checkmate crosshair & arrow animations, right-click tactical arrow drawing on the board overlay, 4 bundled selectable board themes, and move/capture sound effects.

### 🔐 Online Services & Session Security
- **JWT Authentication & Profile Dashboard:** Sign up, log in, view total matches and solved puzzles, and browse paginated match history (`UserDashboardPage`).
- **Single-Device Session Enforcement:** Maintains a managed single active SignalR connection to `/gameHub` across login, lobbies, and matches — automatically handling `"ForceLogout"` if the same account signs in from another device, with clean handoff and teardown to prevent duplicate connections.

---

## 🏗️ Architecture (MVVM)

All **15 WPF Views** follow the **MVVM** pattern using **`CommunityToolkit.Mvvm`** (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`):

- **Views (`UI/Pages/*.xaml` & `*.xaml.cs`):** Bind UI state, timers, visibility (`DataTrigger`s), captured pieces, and button actions directly to ViewModel properties and commands. Code-behind is kept minimal, retaining only `DataContext` wiring, strictly UI-only hooks (such as `PasswordBox.PasswordChanged` and `Loaded`/`Unloaded`), and pure board canvas rendering/mouse interaction (`BoardUI`, `BoardOverlay`, `Crosshair`).
- **ViewModels (`ViewModels/*ViewModel.cs`):** Completely decoupled from WPF UI and navigation APIs (`NavigationService`, `MessageBox`, `Clipboard`, `Dispatcher`) via injected `Action`/`Func` delegates, keeping business logic, SignalR orchestration, and backend API calls cleanly separated and testable.

### Project Structure

```text
ChessEngine/
├── chess.sln
├── README.md
└── chess/
    ├── chess.csproj
    ├── App.xaml / App.xaml.cs
    ├── Core/                        # Coordinates, geometry, chess rules, clocks, helpers
    ├── Engine/                      # Custom ChessAiEngine (Minimax, Alpha-Beta, Quiescence, SEE)
    ├── Enum/                        # AILevel enum
    ├── Images/                      # Bundled WPF Resource PNGs (board themes, crosshair, arrow)
    ├── Infrastructure/
    │   ├── Services/                # SoundService (portable AppContext.BaseDirectory audio loader)
    │   └── StockfishEngine/
    │       ├── StockfishEngine.cs   # UCI process wrapper & position analysis
    │       └── Engines/             # Place stockfish.exe here (gitignored)
    ├── Models/                      # Piece, move, StockfishAnalysis, BackendDtos, SignalR DTOs
    ├── Services/                    # AIService, BackendService (REST + SignalR session), ChessHistoryManager
    ├── Sounds/                      # move.wav, capture.wav (copied to output directory)
    ├── UI/
    │   ├── Controls/                # BoardUI, BoardOverlay, EvaluationBar
    │   ├── Effects/                 # Crosshair & checkmate indicator animations
    │   ├── Factories/               # ImageFactory (Pack URI loader)
    │   ├── Helpers/                 # BoardThemeRenderer, PieceDisplayManager, BoardSelectionVisualizer
    │   └── Pages/                   # 15 WPF Pages / Dialogs (XAML + minimal code-behind)
    └── ViewModels/                  # 15 CommunityToolkit.Mvvm ViewModels
```

---

## 🚀 Getting Started

### Prerequisites
- **Windows 10 / 11** (WPF desktop target: `net9.0-windows`)
- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)**
- **Optional Backend Server:** Online Multiplayer, Authentication, Match History, and Puzzles connect to a companion backend running at `http://localhost:5000` (REST API + SignalR `/gameHub`).

### 1. Clone the Repository
```bash
git clone https://github.com/Kerolos247/ChessEngine.git
cd ChessEngine
```

### 2. Stockfish Setup (Required for AI / Coach / Eval Bar)
> **Important:** `stockfish.exe` (~114 MB) exceeds GitHub's 100 MB file size limit and is intentionally excluded via `.gitignore`. The project builds cleanly without it, and automatically copies it to the output folder once placed in the expected path.

1. Download the Windows Stockfish binary from the official website: **[stockfishchess.org/download](https://stockfishchess.org/download/)**
2. Extract the archive and rename the executable (e.g., `stockfish-windows-x86-64-avx2.exe`) to **`stockfish.exe`**.
3. Place it at the exact path below:
   ```text
   chess/Infrastructure/StockfishEngine/Engines/stockfish.exe
   ```
4. On build, MSBuild automatically copies `stockfish.exe` (and `Sounds/*.wav`) alongside `chess.exe` using `PreserveNewest`, and the app resolves all runtime paths portably via `AppContext.BaseDirectory`.

### 3. Build & Run
```bash
dotnet build chess.sln
dotnet run --project chess/chess.csproj
```

Or open `chess.sln` in **Visual Studio 2022** and press **F5**.

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Frontend / UI** | WPF (`.NET 9`, `net9.0-windows`), XAML, Custom ControlTemplates & Animations |
| **Architecture** | MVVM via [`CommunityToolkit.Mvvm`](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) (`8.4.2`) |
| **AI & Chess Engine** | Custom C# Engine (Minimax, Alpha-Beta, Quiescence, SEE, PSTs), Stockfish UCI, `ChessDotNet` / `ChessDotNetCore` |
| **Real-Time & Networking** | `Microsoft.AspNetCore.SignalR.Client`, `HttpClient` + `System.Text.Json`, JWT Bearer Auth |
| **Audio & Assets** | `System.Media.SoundPlayer`, `NAudio`, Embedded WPF Pack URI Resources (`Images/*.png`) & Output Content (`Sounds/*.wav`) | نفس الشغل بالظبط بالظبط بدون اي تعديل فقط حط فيديو بتاع aicoach في الوصف فقط وابعتهولي كامل صفحه واحده
