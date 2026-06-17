using System;
using System.Diagnostics;
using chess.Models;
namespace chess.Infrastructure.StockfishEngine
{
    public class StockfishEngine : IDisposable
    {
        private readonly Process engine;
        private readonly object engineLock = new object();

        public StockfishEngine(string path, int threads = 2, int hash = 128)
        {
            engine = new Process();
            engine.StartInfo.FileName = path;
            engine.StartInfo.UseShellExecute = false;
            engine.StartInfo.RedirectStandardInput = true;
            engine.StartInfo.RedirectStandardOutput = true;
            engine.StartInfo.CreateNoWindow = true;
            engine.Start(); 

            SendCommand("uci");
            WaitFor("uciok");

            SendCommand($"setoption name Threads value {threads}");
            SendCommand($"setoption name Hash value {hash}");
            SendCommand("isready");
            WaitFor("readyok");
        }
       

        private void SendCommand(string command)
        {
            if (engine.HasExited) return;
            engine.StandardInput.WriteLine(command);
            engine.StandardInput.Flush();
        }

        private void WaitFor(string text)
        {
            string line;
            while ((line = engine.StandardOutput.ReadLine()) != null)
            {
                if (line.Contains(text)) break;
            }
        }

        public Task<string> GetBestMoveAsync(string fen, int depth = 20, int movetimeMs = 0)
        {
            return Task.Run(() =>
            {
                SendCommand("isready");
                WaitFor("readyok");

                SendCommand($"position fen {fen}");

                if (movetimeMs > 0)
                    SendCommand($"go movetime {movetimeMs}");
                else
                    SendCommand($"go depth {depth}");

                string line;
                while ((line = engine.StandardOutput.ReadLine()) != null)
                {
                   
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (line.StartsWith("bestmove"))
                    {
                        var parts = line.Split(' ');
                        if (parts.Length >= 2)
                        {
                            return parts[1]; 
                        }
                        break;
                    }
                }

                return "";
            });
        }

        public void Dispose()
        {
            if (engine != null && !engine.HasExited)
            {
                try
                {
                 
                    SendCommand("quit");

                  
                    if (!engine.WaitForExit(1000))
                    {
                       
                        engine.Kill();
                    }
                }
                catch
                {
                   
                    engine.Kill();
                }
                finally
                {
                   
                    engine.Dispose();
                }
            }

            
            GC.SuppressFinalize(this);
        }
        public Task<StockfishAnalysis> AnalyzePositionAsync(string fen, int moveTimeMs = 2000)
        {
            return Task.Run(() =>
            {
                lock (engineLock)
                {
                    double finalEval = 0; 
                    int mate = 0;
                    bool isMate = false;

                    SendCommand("position fen " + fen);
                    SendCommand($"go movetime {moveTimeMs}");

                    string line;
                    while ((line = engine.StandardOutput.ReadLine()) != null)
                    {
                        if (line.StartsWith("bestmove")) break;

                        if (line.StartsWith("info") && line.Contains("score"))
                        {
                           
                            if (line.Contains("score mate"))
                            {
                                isMate = true;
                                var parts = line.Split(' ');
                                int mateIdx = Array.IndexOf(parts, "mate");
                                if (mateIdx != -1 && int.TryParse(parts[mateIdx + 1], out int m))
                                {
                                    mate = m;
                                }
                            }
                           
                            else if (line.Contains("score cp"))
                            {
                                isMate = false;
                                var parts = line.Split(' ');
                                int cpIdx = Array.IndexOf(parts, "cp");
                                if (cpIdx != -1 && int.TryParse(parts[cpIdx + 1], out int cp))
                                {
                                   
                                    finalEval = cp / 100.0;
                                }
                            }
                        }
                    }

                    
                    if (fen.Split(' ')[1] == "b")
                    {
                        finalEval *= -1;
                        if (isMate) mate *= -1;
                    }

                    return new StockfishAnalysis
                    {
                        eval = finalEval,
                        mate = mate,
                    };
                }
            });
        }
        public async Task<string> GetMoveTacticsAsync(string fenBefore, string move, string fenAfter)
        {
           
            var analysisBefore = await AnalyzePositionAsync(fenBefore, 1000);
            var analysisAfter = await AnalyzePositionAsync(fenAfter, 1000);

          
            string suggestedBestMove = await GetBestMoveAsync(fenBefore, 20);

            bool isWhite = fenBefore.Split(' ')[1] == "w";

           
            string classification = GetMoveClassification(analysisBefore, analysisAfter, isWhite, move, suggestedBestMove);

          
            double diff = Math.Abs(analysisAfter.eval - analysisBefore.eval);
            string tacticHint = "";

            if (move.Contains("+") || move.EndsWith("#")) tacticHint += "Check/Mate! ";
            if (analysisAfter.mate != 0) tacticHint += $"Mate in {Math.Abs(analysisAfter.mate)} detected. ";

          
            return $"FEN After: {fenAfter}, " +
                   $"FEN Before: {fenBefore}, " +
                   $"Move Played: {move}, " +
                   $"Classification: {classification}, " +
                   $"Engine Suggested: {suggestedBestMove}, " +
                   $"Eval Change: {diff:F2}, " +
                   $"Current Eval: {(analysisAfter.mate != 0 ? $"M{analysisAfter.mate}" : analysisAfter.eval.ToString("F2"))}, " +
                   $"Tactics: {tacticHint}";
        }

        public string GetMoveClassification(StockfishAnalysis before, StockfishAnalysis after, bool isWhite, string movePlayed, string bestMove)
        {
           
            if (movePlayed.Trim().ToLower() == bestMove.Trim().ToLower())
            {
                return "Best Move";
            }

         
            if (before.mate != 0 || after.mate != 0)
            {
               
                if (isWhite && before.mate > 0 && after.mate <= 0) return "Blunder";

               
                if (!isWhite && before.mate < 0 && after.mate >= 0) return "Blunder";

              
                if (isWhite && before.mate <= 0 && after.mate < 0) return "Blunder";
                if (!isWhite && before.mate >= 0 && after.mate > 0) return "Blunder";

              
                if (isWhite && before.mate > 0 && after.mate > 0 && after.mate <= before.mate) return "Excellent";
                if (!isWhite && before.mate < 0 && after.mate < 0 && Math.Abs(after.mate) <= Math.Abs(before.mate)) return "Excellent";
            }

            
            double loss = isWhite ? (before.eval - after.eval) : (after.eval - before.eval);

         
            loss = Math.Max(0, loss);

         
            if (loss <= 0.10) return "Excellent";   
            if (loss <= 0.25) return "Good";        
            if (loss <= 0.50) return "Inaccuracy";  
            if (loss <= 1.00) return "Mistake";   

            return "Blunder";                     
        }











    }
}