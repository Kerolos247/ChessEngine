using System;
using System.Diagnostics;
using System.Threading.Tasks;
namespace chess.Infrastructure.StockfishEngine
{
    public class StockfishEngine : IDisposable
    {
        private readonly Process engine;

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
                    if (line.StartsWith("bestmove"))
                    {
                        var parts = line.Split(' ');
                        if (parts.Length < 2) return "";
                        return parts[1];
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
    }
}