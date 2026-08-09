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
        public AIService(ChessAiEngine chessAI,StockfishEngine stockfish)
        {
            this.chessAI = chessAI;
            this.stockfish = stockfish;
        }
        public async Task<string> GetMoveAsync(string fen, AILevel level)
        {
            switch (level)
            {
                case AILevel.Beginner:
                    return  await GetBeginnerMoveAsync(fen);

                case AILevel.AiCoach:
                    return await AiMy(fen);

                case AILevel.Intermediate:
                    return await GetIntermediateMoveAsync(fen);

                case AILevel.CandidateMaster:
                    return  await GetCandidateMasterMoveAsync(fen);

                case AILevel.Grandmaster:
                    return  await GetGrandmasterMoveAsync(fen);

                default:
                    return await stockfish.GetBestMoveAsync(fen);
            }
        }

        public async Task<string> AiMy(string fen)
        {
            return await chessAI.GetBestMove(fen,10);
        }
        private async Task<string> GetBeginnerMoveAsync(string fen)
        {
            string bestMove = await stockfish.GetBestMoveAsync(fen, movetimeMs: 10);
            if(string.IsNullOrEmpty(bestMove) || bestMove == "GAME_OVER")
            {
                return "GAME_OVER";
            }
            return bestMove;
        }
        private async Task<string> GetIntermediateMoveAsync(string fen)
        {
            string bestMove = await stockfish.GetBestMoveAsync(fen, movetimeMs: 20);
            if(string.IsNullOrEmpty(bestMove) || bestMove == "GAME_OVER")
            {
                return "GAME_OVER";
            }
            return bestMove;
        }

        private async Task<string> GetCandidateMasterMoveAsync(string fen)
        {

            string bestMove = await stockfish.GetBestMoveAsync(fen, movetimeMs: 25);

            if(string.IsNullOrEmpty(bestMove) || bestMove == "GAME_OVER")
            {
                return "GAME_OVER";
            }

            return bestMove;
        }
        private async Task<string> GetGrandmasterMoveAsync(string fen)
        {
            
            string bestMove = await stockfish.GetBestMoveAsync(fen, movetimeMs: 60);

            if (string.IsNullOrEmpty(bestMove) || bestMove == "GAME_OVER")
            {
                return "GAME_OVER";
            }

            return bestMove;
        }

        public void Dispose()
        {
            stockfish.Dispose();
        }
       

    }
}