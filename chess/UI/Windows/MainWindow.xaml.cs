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
using static chess.Infrastructure.StockfishEngine.StockfishEngine;
using System.Windows.Media.Animation;

namespace chess
{
    public partial class MainWindow : Window
    {
        private readonly ChessRules game = new ChessRules();
        private readonly BoardUI boardUI;
        private DispatcherTimer Game_Loop;
        private readonly Crosshair crosshairControl;
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine Analsisstockfish;
        private readonly StockfishEngine Playingstockfish;
        private readonly AIService AIService;
        private  DispatcherTimer gameClock;
        private readonly TimeManagement timeMangment;
        private readonly BoardOverlay boardOverlay;
        private AILevel Ailevel;

        public MainWindow(int Minutes, int boardNumber, AILevel Ailevel = AILevel.None)
        {
            InitializeComponent(); // 1️⃣ لازم الأول (WPF objects جاهزة هنا)

            // ===================== Core State =====================
            this.Ailevel = Ailevel;
            boardOverlay = new BoardOverlay();
            timeMangment = new TimeManagement(Minutes);

            // ===================== Game Logic =====================
            game = new ChessRules();

            // ===================== UI Layer =====================
            boardUI = new BoardUI(ChessCanvas, game, boardNumber);

            crosshairControl = new Crosshair(ChessCanvas);

            // ===================== Engines =====================
            string stockfishPath =
                @"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe";

            Playingstockfish = new StockfishEngine(stockfishPath);
            Analsisstockfish=new StockfishEngine(stockfishPath);

            Ai = new ChessAiEngine(boardUI, Player.Black);

            AIService = new AIService(Ai, Playingstockfish);

            // ===================== Events =====================
            boardUI.MoveResult += BoardUI_MoveResult;

            MouseDown += MainWindow_MouseDown;
            KeyDown += MainWindow_KeyDown;

            this.Closed += (s, e) =>
            {
                Playingstockfish.Dispose();
                AIService?.Dispose();
                Analsisstockfish.Dispose();
            };

            // ===================== Timers =====================
            SetupGameLoop();
            SetupGameClock();

            // ===================== UI Init =====================
            InitializeTimersUI();
        }
        private void SetupGameLoop()
        {
            Game_Loop = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(40)
            };

            Game_Loop.Tick += Game_Loop_Tick;
            Game_Loop.Start();
        }
        private void SetupGameClock()
        {
            gameClock = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            gameClock.Tick += GameClock_Tick;
            gameClock.Start();
        }
        private void InitializeTimersUI()
        {
            SetFormattingBlack(timeMangment.GetBlackTime());
            SetFormattingWhite(timeMangment.GetWhiteTime());
        }
        private async void BoardUI_MoveResult(bool obj)
        {
            if(obj)
            {
                string fen = boardUI.BoardToFEN();
                StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen);
                UpdateEvalBarFromStockfish(analysis);

            }
        }

        private async void Game_Loop_Tick(object? sender, EventArgs e)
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

                string fen = boardUI.BoardToFEN();
                string bestmove = await AIService.GetMoveAsync(fen,Ailevel);
                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);
                boardUI.TryMove(from, to);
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

            //StockfishAnalysis analysis = await stockfish.AnalyzePositionAsync(fen);
            //MessageBox.Show(""+analysis.eval+" "+analysis.mate);


            string fen = boardUI.BoardToFEN();
            StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen);
            UpdateEvalBarFromStockfish(analysis);


        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //Pass the mouse click event to the BoardUI to handle tile interactions
            boardUI.Tile_Click(sender, e);

            
            if (e.MouseDevice.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                //Clear any existing overlays arrows when the left mouse button is clicked to ensure a clean board state for the next move
                OverlayCanvas.Children.Clear();
            }
        }

        private void HandleCheck()
        {
            if (game.IsInCheck(Player.White))
            {
                string? square = boardUI.GetKingSquare(Player.White);
                crosshairControl.MovementCrosshair(square);
            }
            else if (game.IsInCheck(Player.Black))
            {
                string? square = boardUI.GetKingSquare(Player.Black);
                crosshairControl.MovementCrosshair(square);
            }
        }

        private void HandleCheckmate()
        {
            if (game.IsCheckMate(Player.White))
            {
                string? square = boardUI.GetKingSquare(Player.White);
                crosshairControl.MovementArrow(square);
                gameClock.Stop();
            }
            else if (game.IsCheckMate(Player.Black))
            {
                string? square = boardUI.GetKingSquare(Player.Black);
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
        // ===================== EVAL BAR =====================

        private void UpdateEvalBarFromStockfish(StockfishAnalysis analysis)
        {
            double percent;

            // 1. حساب النسبة المئوية للتقييم
            if (analysis.mate != 0)
            {
                // في حالة وجود كش مات: البار يمتلئ للأبيض أو يفرغ تماماً للأسود
                Player CurrentPlayer = game.CurrentPlayer();
                if (analysis.mate > 0&&CurrentPlayer==Player.White)
                {
                    percent = 1.0;
                }
                else
                {
                    percent = 0.0;
                }
            }
            else
            {
                // في حالة التقييم العادي بالنقاط (Centipawns)
                percent = NormalizeEval(analysis.eval);
            }

            // 2. تحديث الواجهة مع تطبيق الأنيميشن
            SetEvalBar(percent);
        }

        private double NormalizeEval(int cp)
        {
            // تحديد النطاق لجعل حركة البار منطقية (بين +10 و -10)
            cp = Math.Max(-1000, Math.Min(1000, cp));

            // دالة السيجمويد لتحويل التقييم لنسبة مئوية ناعمة (0.5 تعني تعادل)
            return 1.0 / (1.0 + Math.Exp(-cp / 300.0));
        }

        private void SetEvalBar(double whitePercent)
        {
            // التأكد من أن البار قد تم رسمه فعلياً للحصول على طوله
            double totalHeight = EvalBarBackground.ActualHeight;

            // إذا كان التطبيق في بدايته ولم يحسب الطول بعد، نستخدم طولاً افتراضياً
            if (totalHeight <= 0) totalHeight = 560;

            double targetHeight = totalHeight * whitePercent;

            // 3. إضافة Animation لجعل حركة البار ناعمة جداً مثل Chess.com
            DoubleAnimation heightAnimation = new DoubleAnimation
            {
                To = targetHeight,
                Duration = TimeSpan.FromMilliseconds(500), // مدة الحركة نصف ثانية
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } // حركة انسيابية
            };

            // تطبيق الأنيميشن على الـ Height الخاص بالجزء الأبيض
            WhiteEvalPart.BeginAnimation(Border.HeightProperty, heightAnimation);
        }


    }
}