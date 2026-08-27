using chess.Engine;
using chess.Enum;
using chess.Infrastructure.StockfishEngine;
using System;
using System.Threading.Tasks;

namespace chess.Services
{
    public class AIService
    {
        private readonly StockfishEngine _stockfish;
        private readonly ChessAiEngine _chessAI;
        private readonly Random _random;

        public AIService(ChessAiEngine chessAI, StockfishEngine stockfish)
        {
            _chessAI = chessAI;
            _stockfish = stockfish;
            _random = new Random();
        }

        public async Task<string> GetMoveAsync(string fen, AILevel level)
        {
           
            string move = level switch
            {
                AILevel.Beginner => await GetBeginnerMoveAsync(fen),
                AILevel.AiCoach => await GetAiCoachMoveAsync(fen),
                AILevel.Intermediate => await GetIntermediateMoveAsync(fen),
                AILevel.CandidateMaster => await GetCandidateMasterMoveAsync(fen),
                AILevel.Grandmaster => await GetGrandmasterMoveAsync(fen),
                _ => await _stockfish.GetBestMoveAsync(fen, 30)
            };

            return string.IsNullOrEmpty(move) || move == "GAME_OVER" ? "GAME_OVER" : move;
        }

       
        private async Task<string> GetAiCoachMoveAsync(string fen)
        {
          
            if (_random.Next(100) < 60)
            {
                return await _chessAI.GetBestMove(fen, 10);
            }
            return await _stockfish.GetBestMoveAsync(fen, movetimeMs: 15);
        }

       
        private async Task<string> GetBeginnerMoveAsync(string fen)
        {
            if (_random.Next(100) < 75)
            {
                return await _chessAI.GetBestMove(fen, 10);
            }
            return await _stockfish.GetBestMoveAsync(fen, movetimeMs: 10);
        }

       
        private async Task<string> GetIntermediateMoveAsync(string fen)
        {
            if (_random.Next(100) < 40)
            {
                return await _chessAI.GetBestMove(fen, 10);
            }
            return await _stockfish.GetBestMoveAsync(fen, movetimeMs: 25);
        }

       
        private async Task<string> GetCandidateMasterMoveAsync(string fen)
        {
          
            if (_random.Next(100) < 90)
            {
                return await _stockfish.GetBestMoveAsync(fen, movetimeMs: 40);
            }

          
            return await _chessAI.GetBestMove(fen, 10);
        }

       
        private async Task<string> GetGrandmasterMoveAsync(string fen)
        {
          
            return await _stockfish.GetBestMoveAsync(fen, movetimeMs: 100);
        }

        public void Dispose()
        {
            _stockfish.Dispose();
        }
    }
}