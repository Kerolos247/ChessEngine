using System;
using System.Diagnostics;
using System.Threading.Tasks;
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
                    // تأكد من أن السطر ليس فارغاً
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (line.StartsWith("bestmove"))
                    {
                        var parts = line.Split(' ');
                        if (parts.Length >= 2)
                        {
                            return parts[1]; // هذا هو الكود الآمن بدلاً من Substring
                        }
                        break;
                    }
                }

                return "";
            });
        }

        public void Dispose()
        {
            if (!engine.HasExited)
            {
                SendCommand("quit");
                engine.WaitForExit();
            }
            GC.SuppressFinalize(this);
        }






        public Task<StockfishAnalysis> AnalyzePositionAsync(string fen, int moveTimeMs = 2000)
        {
            return Task.Run(() =>
            {
                lock (engineLock)
                {
                    int eval = 0;
                    int mate = 0;

                    SendCommand("position fen " + fen);
                    SendCommand($"go movetime {moveTimeMs}");

                    string line;

                    while ((line = engine.StandardOutput.ReadLine()) != null)
                    {
                        if (line.StartsWith("bestmove"))
                            break;

                        if (line.StartsWith("info"))
                        {
                            // SAFE MATE PARSE
                            if (line.Contains("score mate"))
                            {
                                var idx = line.IndexOf("score mate");
                                var part = line.Substring(idx + 11).Trim().Split(' ')[0];

                                if (int.TryParse(part, out int m))
                                    mate = m;
                            }

                            // SAFE CP PARSE
                            if (line.Contains("score cp"))
                            {
                                var idx = line.IndexOf("score cp");
                                var part = line.Substring(idx + 9).Trim().Split(' ')[0];

                                if (int.TryParse(part, out int c))
                                    eval = c;
                            }
                        }
                    }

                    return new StockfishAnalysis
                    {
                        eval = eval,
                        mate = mate
                    };
                }
            });
        }
        public class StockfishAnalysis
        {
            public int eval { get; set; }
            public int mate { get; set; }
        }










    }
}