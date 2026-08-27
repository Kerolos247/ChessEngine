using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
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

          
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                engine.StartInfo.WorkingDirectory = directory;
            }

            
            engine.StartInfo.UseShellExecute = false;
            engine.StartInfo.RedirectStandardInput = true;
            engine.StartInfo.RedirectStandardOutput = true;
            engine.StartInfo.CreateNoWindow = true;

         
            engine.Start();

           
            SendCommand("uci");
            WaitFor("uciok");

            SendCommand($"setoption name Threads value {threads}");
            SendCommand($"setoption name Hash value {hash}");
        }

        private void SendCommand(string command)
        {
            if (engine == null || engine.HasExited) return;

            try
            {
                engine.StandardInput.WriteLine(command);
                engine.StandardInput.Flush();
            }
            catch
            {

            }
        }

        private void WaitFor(string text)
        {
            if (engine == null || engine.HasExited) return;

            string line;
            try
            {
                while (!engine.HasExited && (line = engine.StandardOutput.ReadLine()) != null)
                {
                    if (line.Contains(text))
                    {
                        break;
                    }
                }
            }
            catch
            {

            }
        }

        //public Task<string> GetBestMoveAsync(string fen, int depth = 20, int movetimeMs = 0)
        //{
        //    return Task.Run(() =>
        //    {
        //        lock (engineLock)
        //        {
        //            if (engine == null || engine.HasExited)
        //            {
        //                return string.Empty;
        //            }

        //            SendCommand("isready");
        //            WaitFor("readyok");

        //            SendCommand($"position fen {fen}");

        //            if (movetimeMs > 0)
        //            {
        //                SendCommand($"go movetime {movetimeMs}");
        //            }
        //            else
        //            {
        //                SendCommand($"go depth {depth}");
        //            }

        //            string line;
        //            try
        //            {
        //                while (!engine.HasExited && (line = engine.StandardOutput.ReadLine()) != null)
        //                {
        //                    if (string.IsNullOrWhiteSpace(line)) continue;

        //                    if (line.StartsWith("bestmove"))
        //                    {
        //                        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        //                        if (parts.Length >= 2 && parts[1] != "(none)")
        //                        {
        //                            return parts[1].Trim();
        //                        }

        //                        break;
        //                    }
        //                }
        //            }
        //            catch
        //            {

        //            }

        //            return string.Empty;
        //        }
        //    });
        //}
        public Task<string> GetBestMoveAsync(string fen, int depth = 20, int movetimeMs = 0)
        {
            return Task.Run(() =>
            {
                lock (engineLock)
                {
                    if (engine == null || engine.HasExited)
                    {
                        return string.Empty;
                    }

                    // 1. تنظيف شامل للمحرك
                    SendCommand("stop");
                    SendCommand("isready");
                    WaitFor("readyok");

                    SendCommand($"position fen {fen}");

                    if (movetimeMs > 0)
                    {
                        SendCommand($"go movetime {movetimeMs}");
                    }
                    else
                    {
                        SendCommand($"go depth {depth} movetime 2500");
                    }

                    // 2. استخدام التوقيت لحماية الحلقة من الهروب السريع
                    // سنعطي الكود مهلة أقصاها نصف ثانية بانتظار سطر bestmove
                    DateTime startTime = DateTime.Now;
                    double timeoutMilliseconds = movetimeMs > 0 ? movetimeMs + 500 : 3000;

                    try
                    {
                        while (!engine.HasExited)
                        {
                            // حماية ضد التعليق اللانهائي وفي نفس الوقت عدم الخروج المبكر
                            if ((DateTime.Now - startTime).TotalMilliseconds > timeoutMilliseconds)
                            {
                                break;
                            }

                            // قراءة السطر التالي
                            string line = engine.StandardOutput.ReadLine();
                            if (line == null)
                            {
                                // إذا كان فارغاً مؤقتاً، ننتظر 5 مللي ثانية ونكمل للحفاظ على الخيط
                                Task.Delay(5).Wait();
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(line)) continue;
                            if (line.StartsWith("info")) continue;

                            if (line.StartsWith("bestmove"))
                            {
                                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                if (parts.Length >= 2)
                                {
                                    if (parts[1] == "(none)")
                                    {
                                        return "GAME_OVER";
                                    }
                                    return parts[1].Trim();
                                }
                                break;
                            }
                        }
                    }
                    catch
                    {
                        // معالجة خطأ القراءة
                    }

                    // 3. 💡 آلية الإنقاذ الذاتي (Self-Healing / Retry):
                    // إذا وصلنا هنا ورجع نص فارغ بسبب ضيق الوقت (30ms)، نمنح المحرك محاولة أخيرة بـ 100ms
                    if (movetimeMs == 30)
                    {
                        // إعادة استدعاء نفس الدالة بوقت أطول قليلاً لإنقاذ الماتش دون إيقافه
                        SendCommand("stop");
                        SendCommand("position fen " + fen);
                        SendCommand("go movetime 150");

                        // قراءة سريعة للمحاولة الثانية
                        string retryLine;
                        while (!engine.HasExited && (retryLine = engine.StandardOutput.ReadLine()) != null)
                        {
                            if (retryLine.StartsWith("bestmove"))
                            {
                                var p = retryLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                if (p.Length >= 2 && p[1] != "(none)") return p[1].Trim();
                            }
                        }
                    }

                    return string.Empty;
                }
            });
        }

        public Task<StockfishAnalysis> AnalyzePositionAsync(string fen, int depth = 16)
        {
            return Task.Run(() =>
            {
                lock (engineLock)
                {
                    if (engine == null || engine.HasExited)
                    {
                        return new StockfishAnalysis { eval = 0, mate = 0 };
                    }

                    double finalEval = 0;
                    int mate = 0;
                    bool isMate = false;

                    SendCommand("position fen " + fen);
                    SendCommand($"go depth {depth}");

                    string line;
                    try
                    {
                        while (!engine.HasExited && (line = engine.StandardOutput.ReadLine()) != null)
                        {
                            if (line.StartsWith("bestmove")) break;

                            if (line.StartsWith("info") && line.Contains("score"))
                            {
                                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                if (line.Contains("score mate"))
                                {
                                    int mateIdx = Array.IndexOf(parts, "mate");
                                    if (mateIdx != -1 && mateIdx + 1 < parts.Length && int.TryParse(parts[mateIdx + 1], out int m))
                                    {
                                        isMate = true;
                                        mate = m;
                                        finalEval = 0;
                                    }
                                }
                                else if (line.Contains("score cp"))
                                {
                                    int cpIdx = Array.IndexOf(parts, "cp");
                                    if (cpIdx != -1 && cpIdx + 1 < parts.Length && int.TryParse(parts[cpIdx + 1], out int cp))
                                    {
                                        isMate = false;
                                        mate = 0;
                                        finalEval = cp / 100.0;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Stockfish parsing error: {ex.Message}");
                    }

                    var fenParts = fen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (fenParts.Length > 1 && fenParts[1].ToLower() == "b")
                    {
                        if (isMate)
                        {
                            mate = -mate;
                        }
                        else
                        {
                            finalEval = -finalEval;
                        }
                    }

                    return new StockfishAnalysis
                    {
                        eval = finalEval,
                        mate = mate
                    };
                }
            });
        }

        public async Task<string> GetMoveTacticsAsync(string fenBefore, string move, string fenAfter)
        {
           
            string suggestedBestMove = await GetBestMoveAsync(fenBefore, 20);

            var analysisBefore = await AnalyzePositionAsync(fenBefore, 1000);
            var analysisAfter = await AnalyzePositionAsync(fenAfter, 1000);

            bool isWhite = true;
            try
            {
                var fenParts = fenBefore.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (fenParts.Length > 1)
                {
                    isWhite = fenParts[1] == "w";
                }
            }
            catch
            {

            }

            string classification = GetMoveClassification(analysisBefore, analysisAfter, isWhite, move, suggestedBestMove);

            double diff = Math.Abs(analysisAfter.eval - analysisBefore.eval);
            string tacticHint = "";

            if (!string.IsNullOrEmpty(move) && (move.Contains("+") || move.EndsWith("#"))) tacticHint += "Check/Mate! ";
            if (analysisAfter.mate != 0) tacticHint += $"Mate in {Math.Abs(analysisAfter.mate)} detected. ";

            return classification;
        }

        public string GetMoveClassification(StockfishAnalysis before, StockfishAnalysis after, bool isWhite, string movePlayed, string bestMove)
        {
            if (string.IsNullOrEmpty(movePlayed))
            {
                return "Inaccuracy";
            }

         
            if (movePlayed.EndsWith("#"))
            {
                return "Best Move";
            }

            
            if (!string.IsNullOrEmpty(bestMove) && movePlayed.Trim().Equals(bestMove.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return "Best Move";
            }

            if (before.mate != 0 || after.mate != 0)
            {
                if (isWhite)
                {
                   
                    if (after.mate > 0 && (before.mate <= 0 || after.mate <= before.mate)) return "Best Move";

                  
                    if (after.mate < 0 && before.mate >= 0) return "Blunder";

                   
                    if (before.mate > 0 && after.mate <= 0) return "Blunder";

                   
                    if (before.mate > 0 && after.mate > 0 && after.mate > before.mate) return "Inaccuracy";

                
                    if (before.mate < 0 && after.mate < 0) return "Inaccuracy";
                }
                else 
                {
                  
                    if (after.mate < 0 && (before.mate >= 0 || Math.Abs(after.mate) <= Math.Abs(before.mate))) return "Best Move";

                   
                    if (after.mate > 0 && before.mate <= 0) return "Blunder";

                   
                    if (before.mate < 0 && after.mate >= 0) return "Blunder";

                   
                    if (before.mate < 0 && after.mate < 0 && Math.Abs(after.mate) > Math.Abs(before.mate)) return "Inaccuracy";

                    
                    if (before.mate > 0 && after.mate > 0) return "Inaccuracy";
                }
            }

          
            double evalBeforeForPlayer = isWhite ? before.eval : -before.eval;
            double evalAfterForPlayer = isWhite ? after.eval : -after.eval;

            double loss = evalBeforeForPlayer - evalAfterForPlayer;
            loss = Math.Max(0, loss); 

           
            if (evalAfterForPlayer >= 3.0)
            {
                if (loss <= 1.00) return "Best Move";
                if (loss <= 2.50) return "Excellent";
                return "Good";
            }

           
            if (loss <= 0.15) return "Excellent";
            if (loss <= 0.40) return "Good";
            if (loss <= 0.90) return "Inaccuracy";
            if (loss <= 1.75) return "Mistake";

            return "Blunder";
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
                    try { engine.Kill(); } catch { }
                }
                finally
                {
                    engine.Dispose();
                }
            }

            GC.SuppressFinalize(this);
        }
    }
}