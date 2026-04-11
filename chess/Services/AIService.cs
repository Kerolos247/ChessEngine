using chess.Engine;
using chess.Enum;
using chess.Infrastructure.StockfishEngine;
using System.Threading.Tasks;

namespace chess.Services
{
    public class AIService
    {
        private readonly StockfishEngine stockfish;
        private readonly ChessAiEngine chessAI;

        private int beginnerCounter = 0;
        private int intermediateCounter = 0;

        private const int BeginnerDepth = 5;
        private const int IntermediateDepth = 8;

        private const int BeginnerLimit = 4;
        private const int IntermediateLimit = 6;

        public AIService(ChessAiEngine chessAI, StockfishEngine stockfish)
        {
            this.chessAI = chessAI;
            this.stockfish = stockfish;
        }
        public async Task<string> GetMoveAsync(string fen, AILevel level)
        {
            switch (level)
            {
                case AILevel.Beginner:
                    return await GetBeginnerMoveAsync(fen);

                case AILevel.Intermediate:
                    return await GetIntermediateMoveAsync(fen);

                case AILevel.CandidateMaster:
                    return await GetCandidateMasterMoveAsync(fen);

                case AILevel.Grandmaster:
                    return await GetGrandmasterMoveAsync(fen);

                default:
                    return await stockfish.GetBestMoveAsync(fen);
            }
        }
        public async Task<string> AiMy(string fen)
        {
            return chessAI.GetBestMove();
        }
        private async Task<string> GetBeginnerMoveAsync(string fen)
        {
            return await stockfish.GetBestMoveAsync(fen, movetimeMs: 10);
        }
        private async Task<string> GetIntermediateMoveAsync(string fen)
        {
            return await stockfish.GetBestMoveAsync(fen, movetimeMs: 20);
        }
        
        private async Task<string> GetCandidateMasterMoveAsync(string fen)
        {
           
            return await stockfish.GetBestMoveAsync(fen, movetimeMs: 25);
        }
        private async Task<string> GetGrandmasterMoveAsync(string fen)
        {
           
            return await stockfish.GetBestMoveAsync(fen, movetimeMs: 30);
        }
        public void Dispose()
        {
            stockfish.Dispose();
        }
        //private async Task<string> GetBeginnerMoveAsync(string fen)
        //{
        //    beginnerCounter++;

        //    if (beginnerCounter >= BeginnerLimit)
        //    {
        //        beginnerCounter = 0;
        //        return chessAI.GetBestMove();
        //    }

        //    return await stockfish.GetBestMoveAsync(fen,movetimeMs:25);
        //}

        //private async Task<string> GetIntermediateMoveAsync(string fen)
        //{
        //    intermediateCounter++;

        //    if (intermediateCounter >= IntermediateLimit)
        //    {
        //        intermediateCounter = 0;
        //        return chessAI.GetBestMove();
        //    }

        //    return await stockfish.GetBestMoveAsync(fen,movetimeMs:50);
        //}

    }
}