using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using chess.Services;
using chess.Enum;
using ChessDotNet;
using chess.AI.Internal;
using chess.AI.External;

namespace chess
{
    public partial class MainWindow : Window
    {
        private ChessRules game = new ChessRules();
        private BoardUI BoardUI;
        private DispatcherTimer timer;
        private Crosshair crosshairControl;
        private ChessAiEngine Ai;
        StockfishEngine stockfish;
        AIService AIService;

        public MainWindow()
        {

            InitializeComponent();
            //Run Stockfish from the specified path
            stockfish = new StockfishEngine(@"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe");

            // Initialize the chess game and UI
            BoardUI = new BoardUI(ChessCanvas, game);

            //AI setup
            Ai = new ChessAiEngine(BoardUI, Player.Black);

            //Initialize Animation the Check and Checkmate Crosshair
            crosshairControl = new Crosshair(ChessCanvas);
            //AI Service setup
            AIService = new AIService(Ai, stockfish);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += Timer_Tick;
            timer.Start();
            MouseDown += MainWindow_MouseDown;
            KeyDown += MainWindow_KeyDown;

            // ===== Added line to dispose AIService when window closes =====
            this.Closed += (s, e) => AIService.Dispose();
        }



        private async void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

            string fen = BoardUI.BoardToFEN();
            string bestmove = await AIService.GetMoveAsync(fen, AILevel.CandidateMaster);
            string from = bestmove.Substring(0, 2);
            string to = bestmove.Substring(2, 2);
            BoardUI.TryMove(from, to);
        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            BoardUI.Tile_Click(sender, e);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateCheckHighlight();
            
        }

        private void UpdateCheckHighlight()
        {
            crosshairControl.CrosshairImage.Visibility = Visibility.Hidden;
            crosshairControl.Arrow.Visibility = Visibility.Hidden;

            // ===== CHECK =====
            if (game.IsInCheck(Player.White))
            {
                string square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MoveCrosshairTo(square);
            }
            else if (game.IsInCheck(Player.Black))
            {
                string square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MoveCrosshairTo(square);
            }

            // ===== CHECKMATE =====
            if (game.IsCheckMate(Player.White))
            {
                string square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MoveArrowCheckmate(square);
            }
            else if (game.IsCheckMate(Player.Black))
            {
                string square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MoveArrowCheckmate(square);
            }
            if (game.IsDraw())
            {
                MessageBox.Show("The game is a draw!");
            }
        }
    }
}