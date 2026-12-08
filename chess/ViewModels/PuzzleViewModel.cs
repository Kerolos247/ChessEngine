using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChessDotNet;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Services;

namespace chess.ViewModels
{
    public partial class PuzzleViewModel : ObservableObject
    {
        private readonly Action _resetBoardVisuals;
        private readonly Action<string> _loadFenOnBoard;
        private readonly Action<string> _executeUciMoveOnBoard;
        private readonly Func<Player> _getBoardWhoseTurn;
        private readonly Action<string, string> _drawHintOnBoard;
        private readonly Action _navigateToDashboard;

        private Guid _currentPuzzleId;
        private List<string> _solutionMoves = new List<string>();
        private int _currentMoveIndex = 0;
        private bool _isPuzzleSolved = false;
        private bool _isAutoPlayingMove = false;
        private Player _playerColor = Player.White;

        [ObservableProperty]
        private string _puzzleIdText = "Loading...";

        [ObservableProperty]
        private string _turnIndicatorText = "Find the best move";

        [ObservableProperty]
        private string _statusTitle = "READY";

        [ObservableProperty]
        private string _statusMessage = "Select a piece and make the winning move!";

        [ObservableProperty]
        private string _statusTitleColorHex = "#FF6C63FF";

        [ObservableProperty]
        private string _statusBorderColorHex = "#FF3D3D5C";

        [ObservableProperty]
        private string _progressText = "Move 0 / 0";

        public bool CanInteractWithBoard => !_isPuzzleSolved && !_isAutoPlayingMove && _solutionMoves.Count > 0;

        public Player PlayerColor => _playerColor;

        public PuzzleViewModel(
            Action resetBoardVisuals,
            Action<string> loadFenOnBoard,
            Action<string> executeUciMoveOnBoard,
            Func<Player> getBoardWhoseTurn,
            Action<string, string> drawHintOnBoard,
            Action navigateToDashboard)
        {
            _resetBoardVisuals = resetBoardVisuals;
            _loadFenOnBoard = loadFenOnBoard;
            _executeUciMoveOnBoard = executeUciMoveOnBoard;
            _getBoardWhoseTurn = getBoardWhoseTurn;
            _drawHintOnBoard = drawHintOnBoard;
            _navigateToDashboard = navigateToDashboard;
        }

        [RelayCommand]
        public async Task LoadNextPuzzleAsync()
        {
            _isPuzzleSolved = false;
            _isAutoPlayingMove = true;
            _resetBoardVisuals();

            SetBanner("LOADING", "Fetching an unsolved puzzle from server...", "#FF6C63FF");

            var puzzle = await BackendService.Instance.GetRandomUnsolvedPuzzleAsync();
            if (puzzle == null)
            {
                SetBanner("NO PUZZLES", "Could not load an unsolved puzzle. Ensure you are logged in and the backend is running.", "#FFFF5555");
                _isAutoPlayingMove = false;
                return;
            }

            _currentPuzzleId = puzzle.PuzzleId;
            PuzzleIdText = $"Puzzle #{puzzle.PuzzleId.ToString()[..8].ToUpperInvariant()}";

            _solutionMoves = puzzle.SolutionMoves
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            _currentMoveIndex = 0;

            _loadFenOnBoard(puzzle.FenBoardState);

            if (_solutionMoves.Count >= 2)
            {
                SetBanner("OPPONENT MOVING...", "Watch the opponent's setup move...", "#FFFFB74D");
                await Task.Delay(550);
                _executeUciMoveOnBoard(_solutionMoves[0]);
                _currentMoveIndex = 1;
            }

            _playerColor = _getBoardWhoseTurn();
            string colorName = _playerColor == Player.White ? "WHITE" : "BLACK";
            TurnIndicatorText = $"Play as {colorName} — Find best move";
            UpdateProgressText();
            SetBanner("YOUR TURN", $"You are playing {colorName}. Click or drag your piece to make the winning move!", "#FF6C63FF");

            _isAutoPlayingMove = false;
        }

        public async Task HandlePlayerAttemptAsync(string fromSquare, string toSquare)
        {
            if (_currentMoveIndex >= _solutionMoves.Count)
            {
                return;
            }

            string expectedMove = _solutionMoves[_currentMoveIndex].Trim().ToLowerInvariant();
            string attemptedBase = (fromSquare + toSquare).ToLowerInvariant();

            bool isCorrect = expectedMove.StartsWith(attemptedBase, StringComparison.OrdinalIgnoreCase) &&
                             (expectedMove.Length == 4 || expectedMove.Length == 5);

            if (!isCorrect)
            {
                SetBanner("✗ INCORRECT MOVE", $"'{fromSquare} → {toSquare}' is not the best move. Try again!", "#FFFF5555");
                return;
            }

            _isAutoPlayingMove = true;

            _executeUciMoveOnBoard(expectedMove);
            _currentMoveIndex++;
            UpdateProgressText();

            if (_currentMoveIndex >= _solutionMoves.Count)
            {
                await CompletePuzzleAsync();
                _isAutoPlayingMove = false;
                return;
            }

            SetBanner("✓ CORRECT MOVE!", "Great find! Opponent is responding...", "#FF4CAF50");
            await Task.Delay(500);

            string opponentReply = _solutionMoves[_currentMoveIndex];
            _executeUciMoveOnBoard(opponentReply);
            _currentMoveIndex++;
            UpdateProgressText();

            if (_currentMoveIndex >= _solutionMoves.Count)
            {
                await CompletePuzzleAsync();
            }
            else
            {
                SetBanner("YOUR TURN", "Keep going! Find the next winning move.", "#FF6C63FF");
            }

            _isAutoPlayingMove = false;
        }

        [RelayCommand]
        private void ShowHint()
        {
            if (_isPuzzleSolved || _currentMoveIndex >= _solutionMoves.Count)
            {
                return;
            }

            string nextMove = _solutionMoves[_currentMoveIndex];
            if (nextMove.Length >= 4)
            {
                string from = nextMove.Substring(0, 2);
                string to = nextMove.Substring(2, 2);
                _drawHintOnBoard(from, to);
                SetBanner("💡 HINT", $"Move the highlighted piece from {from.ToUpperInvariant()} to {to.ToUpperInvariant()}.", "#FFFFB74D");
            }
        }

        [RelayCommand]
        private void BackToDashboard()
        {
            _navigateToDashboard();
        }

        private async Task CompletePuzzleAsync()
        {
            _isPuzzleSolved = true;
            SetBanner("🎉 PUZZLE SOLVED!", "Saving your progress to the server...", "#FF4CAF50");

            bool saved = await BackendService.Instance.MarkPuzzleAsSolvedAsync(_currentPuzzleId);
            if (saved)
            {
                SetBanner("🎉 PUZZLE SOLVED!", "Congratulations! This puzzle has been marked as solved in your profile. Click 'Load Next Puzzle' to continue!", "#FF4CAF50");
            }
            else
            {
                SetBanner("🎉 PUZZLE COMPLETED!", "Puzzle solved! (Could not sync to profile — check login status).", "#FFFFB74D");
            }
        }

        private void UpdateProgressText()
        {
            ProgressText = $"Step {_currentMoveIndex} of {_solutionMoves.Count}";
        }

        private void SetBanner(string title, string message, string hexColor)
        {
            StatusTitle = title;
            StatusTitleColorHex = hexColor;
            StatusMessage = message;
            StatusBorderColorHex = hexColor;
        }
    }
}
