using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using chess.Services;
using chess.Enum;
using ChessDotNet;
using chess.UI.Controls;
using chess.Core;
using chess.Infrastructure.StockfishEngine;
using chess.Engine;
using chess.UI.Effects;

namespace chess
{
    public partial class MainWindow : Window
    {
        private readonly ChessRules game = new ChessRules();
        private readonly BoardUI BoardUI;
        private readonly DispatcherTimer Game_Loop;
        private readonly Crosshair crosshairControl;
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine stockfish;
        private readonly AIService AIService;
        private readonly DispatcherTimer gameClock;
        private readonly TimeManagement timeMangment;
        private readonly BoardOverlay boardOverlay;
        private AILevel Ailevel;

        public MainWindow(int Minutes, int boardNumber ,AILevel Ailevel =AILevel.None)
        {
            //Initialize the board overlay for drawing arrows
            boardOverlay = new BoardOverlay();


            this.Ailevel = Ailevel;

            InitializeComponent();

            //Initialize the time management system with the specified minutes for each player
            timeMangment = new TimeManagement(Minutes);

            //Initialize the Stockfish engine with the path to the executable
            stockfish = new StockfishEngine(@"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe");

            //Initialize the Chess MY AI engine, passing the BoardUI and setting it to play as Black
            Ai = new ChessAiEngine(BoardUI, Player.Black);

            //Initialize the BoardUI with the chess canvas, game logic, and selected board number
            BoardUI = new BoardUI(ChessCanvas, game, boardNumber);


            //Initialize the crosshair control, passing the chess canvas for drawing
            crosshairControl = new Crosshair(ChessCanvas);


            //Initialize the AI service, passing both the Chess MY AI engine and the Stockfish engine for move generation
            AIService = new AIService(Ai, stockfish);



            //Set up the main game loop using a DispatcherTimer to handle game updates and checks at regular intervals
            Game_Loop = new DispatcherTimer();
            Game_Loop.Interval = TimeSpan.FromMilliseconds(40);
            Game_Loop.Tick += Game_Loop_Tick;
            Game_Loop.Start();



            //Set up the game clock using another DispatcherTimer to handle the countdown for each player's time and update the display accordingly
            gameClock = new DispatcherTimer();
            gameClock.Interval = TimeSpan.FromSeconds(1);
            gameClock.Tick += GameClock_Tick;
            gameClock.Start();


            //Initialize the timer displays for both players using the time management system to get the initial formatted time
            SetFormattingBlack(timeMangment.GetBlackTime());
            SetFormattingWhite(timeMangment.GetWhiteTime());


            //Attach event handlers for mouse clicks and keyboard input to handle player interactions with the board and AI moves
            MouseDown += MainWindow_MouseDown;
            KeyDown += MainWindow_KeyDown;


            //Ensure that the Stockfish engine is properly disposed of when the window is closed to free up resources
            this.Closed += (s, e) => AIService.Dispose();
        }

        private void Game_Loop_Tick(object? sender, EventArgs e)
        {
            //Hide the crosshair at the beginning of each loop to ensure it only shows when needed
            crosshairControl.HideCrosshair();

            //Handle checks King 
            HandleCheck();


            //Handle checkmate King
            HandleCheckmate();

            //Handle Draw Game
            HandleDraw();

           
            AiPlay(Ailevel);

            //Check if time is over for either player
            if (timeMangment.IsTimeOver())
            {
                StopGame();

                if(timeMangment.GetWinner()==Player.Black)
                    MessageBox.Show("Black wins on time!");
                else
                    MessageBox.Show("White wins on time!");

                CloseWindowAndStart();
            }
        }
        private async void AiPlay(AILevel Ailevel)
        {
            if (Ailevel == AILevel.None)
                return;
            //Get the current player
            Player CurrentPlayer = game.CurrentPlayer();

            //If the current player is Black, use the AI service to get the best move based on the current board state in FEN format and make the move on the board
            if (CurrentPlayer == Player.Black)
            {

                string fen = BoardUI.BoardToFEN();
                string bestmove = await AIService.GetMoveAsync(fen,Ailevel);
                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);
                BoardUI.TryMove(from, to);
            }

        }
        private void GameClock_Tick(object sender, EventArgs e)
        {
            //Get the current player 
            Player CurrentPlayer = game.CurrentPlayer();


            if (CurrentPlayer == Player.White)
                timeMangment.DecreaseWhiteTime();//Decrease the white player's time
            else
                timeMangment.DecreaseBlackTime();//Decrease the black player's time


            //Update the timer display for both players
            this.BottomTimerText.Text = timeMangment.GetFormattedTimeWhite();
            this.TopTimerText.Text = timeMangment.GetFormattedTimeBlack();
        }



        //Helper methods to update the timer displays for both players using the time management system to get the formatted time
        private void SetFormattingBlack(int Seconde)
            =>this.TopTimerText.Text = TimeSpan.FromSeconds(Seconde).ToString(@"mm\:ss");
        private void SetFormattingWhite(int Seconde)
            =>this.BottomTimerText.Text = TimeSpan.FromSeconds(Seconde).ToString(@"mm\:ss");


        private async void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            
        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //Pass the mouse click event to the BoardUI to handle tile interactions
            BoardUI.Tile_Click(sender, e);
            if(e.MouseDevice.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                //Clear any existing overlays arrows when the left mouse button is clicked to ensure a clean board state for the next move
                OverlayCanvas.Children.Clear();
            }
        }

        private void HandleCheck()
        {
            if (game.IsInCheck(Player.White))
            {
                string? square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MovementCrosshair(square);
            }
            else if (game.IsInCheck(Player.Black))
            {
                string? square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MovementCrosshair(square);
            }
        }

        private void HandleCheckmate()
        {
            if (game.IsCheckMate(Player.White))
            {
                string? square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MovementArrow(square);
                gameClock.Stop();
            }
            else if (game.IsCheckMate(Player.Black))
            {
                string? square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MovementArrow(square);
                gameClock.Stop();
            }
        }

        private void HandleDraw()
        {
            if (game.IsDraw())
            {
                gameClock.Stop();
                MessageBox.Show("The game is a draw!");
            }
        }
        private void StopGame()
        {
            Game_Loop.Stop();
            gameClock.Stop();
        }
        private void CloseWindowAndStart()
        {
            StartWindow mainWindow = new StartWindow();
            mainWindow.Show();
            this.Close();
        }

        // ===================== 🏹 ARROW EVENTS =====================

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.RightButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                boardOverlay.SetArrowStart(pos);

               
                Line newLine = boardOverlay.CreateLine();

                if (newLine != null)
                {
                   
                    boardOverlay.SetCurrentArrow(newLine);

                  
                    OverlayCanvas.Children.Add(newLine);
                }
            }
        }

        private void Overlay_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
           
            if (boardOverlay.GetArrowStart() != null &&
                boardOverlay.GetCurrentArrow() != null)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                boardOverlay.UpdateLine(pos);
               
            }
        }
        private void Overlay_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DrawArrowHead();
            boardOverlay.Restart();
        }

        private void DrawArrowHead()
        {
            
            var head = boardOverlay.DrawArrowHead();

           
            if (head != null)
            {
                OverlayCanvas.Children.Add(head);
            }
        }


    }
}