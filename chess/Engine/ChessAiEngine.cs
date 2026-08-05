using System.Windows.Controls;
using chess.UI.Controls;
using ChessDotNet;

namespace chess.Engine
{
    public class ChessAiEngine
    {
        //    private readonly BoardUI boardUI;
        //    private readonly Player aiPlayer;
        //    public int maxDepth = 20;

        //    private Dictionary<string, (int depth, int score, int flag)> transpositionTable = new Dictionary<string, (int depth, int score, int flag)>();

        //    private static readonly Dictionary<string, int> PieceValues = new Dictionary<string, int>()
        //    {
        //        {"♙", 100}, {"♟", 100},
        //        {"♘", 320}, {"♞", 320},
        //        {"♗", 330}, {"♝", 330},
        //        {"♖", 500}, {"♜", 500},
        //        {"♕", 900}, {"♛", 900},
        //        {"♔", 20000}, {"♚", 20000}
        //    };

        //    public ChessAiEngine(BoardUI boardUI, Player aiPlayer)
        //    {
        //        this.boardUI = boardUI;
        //        this.aiPlayer = aiPlayer;
        //    }

        //    public string GetBestMove(string fen = "", int depthO = 20)
        //    {
        //        string bestMove = null;
        //        transpositionTable.Clear();

        //        for (int depth = 1; depth <= maxDepth; depth++)
        //        {
        //            string currentBest = null;
        //            int bestScore = int.MinValue + 1;

        //            List<(string From, string To)> moves = GetAllValidMoves(boardUI, aiPlayer);
        //            OrderMoves(boardUI, moves, aiPlayer);

        //            foreach (var move in moves)
        //            {
        //                int seeBefore = SEE(boardUI, move, aiPlayer);
        //                if (seeBefore < -50)
        //                {
        //                    continue;
        //                }

        //                BoardUI temp = CloneBoard(boardUI);
        //                temp.TryMove(move.From, move.To, boardUI.currentPlayerOnline);

        //                int score = MiniMax(temp, depth - 1, int.MinValue + 1, int.MaxValue - 1, false);

        //                if (score > bestScore)
        //                {
        //                    bestScore = score;
        //                    currentBest = move.From + move.To;
        //                }
        //            }

        //            if (currentBest != null)
        //            {
        //                bestMove = currentBest;
        //            }
        //        }

        //        return bestMove;
        //    }

        //    private int MiniMax(BoardUI board, int depth, int alpha, int beta, bool maximizing)
        //    {
        //        string turnFlag = "";
        //        if (maximizing)
        //        {
        //            turnFlag = "1";
        //        }
        //        else
        //        {
        //            turnFlag = "0";
        //        }
        //        string boardKey = BoardToString(board) + turnFlag;

        //        if (transpositionTable.TryGetValue(boardKey, out var entry))
        //        {
        //            if (entry.depth >= depth)
        //            {
        //                if (entry.flag == 0)
        //                {
        //                    return entry.score;
        //                }
        //                if (entry.flag == 1)
        //                {
        //                    alpha = Math.Max(alpha, entry.score);
        //                }
        //                if (entry.flag == 2)
        //                {
        //                    beta = Math.Min(beta, entry.score);
        //                }
        //                if (alpha >= beta)
        //                {
        //                    return entry.score;
        //                }
        //            }
        //        }

        //        if (depth == 0)
        //        {
        //            return Quiescence(board, alpha, beta, maximizing);
        //        }

        //        Player currentPlayer;
        //        if (maximizing)
        //        {
        //            currentPlayer = aiPlayer;
        //        }
        //        else
        //        {
        //            currentPlayer = Opponent(aiPlayer);
        //        }

        //        List<(string From, string To)> moves = GetAllValidMoves(board, currentPlayer);

        //        if (moves.Count == 0)
        //        {
        //            return EvaluateBoard(board);
        //        }

        //        OrderMoves(board, moves, currentPlayer);

        //        int originalAlpha = alpha;
        //        int bestValue;
        //        if (maximizing)
        //        {
        //            bestValue = int.MinValue + 1;
        //        }
        //        else
        //        {
        //            bestValue = int.MaxValue - 1;
        //        }

        //        foreach (var move in moves)
        //        {
        //            int see = SEE(board, move, currentPlayer);
        //            if (see < -150)
        //            {
        //                continue;
        //            }

        //            BoardUI temp = CloneBoard(board);
        //            temp.TryMove(move.From, move.To, board.currentPlayerOnline);

        //            bool nextMaximizing = !maximizing;
        //            int eval = MiniMax(temp, depth - 1, alpha, beta, nextMaximizing);

        //            if (maximizing)
        //            {
        //                if (eval > bestValue)
        //                {
        //                    bestValue = eval;
        //                }
        //                alpha = Math.Max(alpha, eval);
        //            }
        //            else
        //            {
        //                if (eval < bestValue)
        //                {
        //                    bestValue = eval;
        //                }
        //                beta = Math.Min(beta, eval);
        //            }

        //            if (beta <= alpha)
        //            {
        //                break;
        //            }
        //        }

        //        int flag;
        //        if (bestValue <= originalAlpha)
        //        {
        //            flag = 2;
        //        }
        //        else if (bestValue >= beta)
        //        {
        //            flag = 1;
        //        }
        //        else
        //        {
        //            flag = 0;
        //        }

        //        transpositionTable[boardKey] = (depth, bestValue, flag);

        //        return bestValue;
        //    }

        //    private int Quiescence(BoardUI board, int alpha, int beta, bool maximizing)
        //    {
        //        int standPat = EvaluateBoard(board);

        //        if (maximizing)
        //        {
        //            if (standPat >= beta)
        //            {
        //                return beta;
        //            }
        //            if (standPat > alpha)
        //            {
        //                alpha = standPat;
        //            }
        //        }
        //        else
        //        {
        //            if (standPat <= alpha)
        //            {
        //                return alpha;
        //            }
        //            if (standPat < beta)
        //            {
        //                beta = standPat;
        //            }
        //        }

        //        Player currentPlayer;
        //        if (maximizing)
        //        {
        //            currentPlayer = aiPlayer;
        //        }
        //        else
        //        {
        //            currentPlayer = Opponent(aiPlayer);
        //        }

        //        List<(string From, string To)> moves = GetAllValidMoves(board, currentPlayer);
        //        OrderMoves(board, moves, currentPlayer);

        //        foreach (var move in moves)
        //        {
        //            int r = 8 - (move.To[1] - '0');
        //            int c = move.To[0] - 'a';
        //            if (board.GetPieceAt(r, c) == "")
        //            {
        //                continue;
        //            }

        //            int see = SEE(board, move, currentPlayer);
        //            if (see < 0)
        //            {
        //                continue;
        //            }

        //            BoardUI temp = CloneBoard(board);
        //            temp.TryMove(move.From, move.To, board.currentPlayerOnline);

        //            bool nextMaximizing = !maximizing;
        //            int score = Quiescence(temp, alpha, beta, nextMaximizing);

        //            if (maximizing)
        //            {
        //                if (score >= beta)
        //                {
        //                    return beta;
        //                }
        //                if (score > alpha)
        //                {
        //                    alpha = score;
        //                }
        //            }
        //            else
        //            {
        //                if (score <= alpha)
        //                {
        //                    return alpha;
        //                }
        //                if (score < beta)
        //                {
        //                    beta = score;
        //                }
        //            }
        //        }

        //        if (maximizing)
        //        {
        //            return alpha;
        //        }
        //        else
        //        {
        //            return beta;
        //        }
        //    }

        //    private int SEE(BoardUI board, (string From, string To) move, Player attacker)
        //    {
        //        int tr = 8 - (move.To[1] - '0');
        //        int tc = move.To[0] - 'a';
        //        int fr = 8 - (move.From[1] - '0');
        //        int fc = move.From[0] - 'a';

        //        string targetPiece = board.GetPieceAt(tr, tc);
        //        string attackerPiece = board.GetPieceAt(fr, fc);

        //        if (string.IsNullOrEmpty(attackerPiece))
        //        {
        //            return 0;
        //        }

        //        if (string.IsNullOrEmpty(targetPiece))
        //        {
        //            return -GetHangingPenalty(board, move.To, attacker);
        //        }

        //        int capturedValue = GetPieceValue(targetPiece);

        //        BoardUI temp = CloneBoard(board);
        //        temp.TryMove(move.From, move.To, board.currentPlayerOnline);

        //        int recaptureGain = SEESquare(temp, move.To, Opponent(attacker));

        //        int gain = capturedValue - recaptureGain;

        //        return gain;
        //    }

        //    private int SEESquare(BoardUI board, string square, Player attacker)
        //    {
        //        List<(string From, string To)> attackerMoves = GetAllValidMoves(board, attacker);
        //        (string From, string To)? cheapest = null;
        //        int cheapestVal = int.MaxValue;

        //        foreach (var mv in attackerMoves)
        //        {
        //            if (mv.To != square)
        //            {
        //                continue;
        //            }
        //            int r = 8 - (mv.From[1] - '0');
        //            int c = mv.From[0] - 'a';
        //            string p = board.GetPieceAt(r, c);
        //            int v = GetPieceValue(p);
        //            if (v < cheapestVal)
        //            {
        //                cheapestVal = v;
        //                cheapest = mv;
        //            }
        //        }

        //        if (cheapest == null)
        //        {
        //            return 0;
        //        }

        //        int tr = 8 - (square[1] - '0');
        //        int tc = square[0] - 'a';
        //        string target = board.GetPieceAt(tr, tc);
        //        if (string.IsNullOrEmpty(target))
        //        {
        //            return 0;
        //        }

        //        int captured = GetPieceValue(target);

        //        BoardUI temp = CloneBoard(board);
        //        temp.TryMove(cheapest.Value.From, cheapest.Value.To, board.currentPlayerOnline);

        //        int recapture = SEESquare(temp, square, Opponent(attacker));
        //        return Math.Max(0, captured - recapture);
        //    }

        //    private int GetHangingPenalty(BoardUI board, string square, Player owner)
        //    {
        //        int r = 8 - (square[1] - '0');
        //        int c = square[0] - 'a';
        //        string piece = board.GetPieceAt(r, c);
        //        if (string.IsNullOrEmpty(piece))
        //        {
        //            return 0;
        //        }

        //        Player opp = Opponent(owner);
        //        int attackGain = SEESquare(board, square, opp);
        //        int defenseGain = SEESquare(board, square, owner);

        //        return Math.Max(0, attackGain - defenseGain);
        //    }

        //    private int GetPieceValue(string piece)
        //    {
        //        if (string.IsNullOrEmpty(piece))
        //        {
        //            return 0;
        //        }
        //        if (PieceValues.TryGetValue(piece, out int v))
        //        {
        //            return v;
        //        }
        //        else
        //        {
        //            return 0;
        //        }
        //    }

        //    private int EvaluateBoard(BoardUI board)
        //    {
        //        int score = 0;
        //        return score;
        //    }

        //    private void OrderMoves(BoardUI board, List<(string From, string To)> moves, Player player)
        //    {
        //        moves.Sort((a, b) => MoveScore(board, b, player).CompareTo(MoveScore(board, a, player)));
        //    }

        //    private int MoveScore(BoardUI board, (string From, string To) move, Player player)
        //    {
        //        int r = 8 - (move.To[1] - '0');
        //        int c = move.To[0] - 'a';
        //        string target = board.GetPieceAt(r, c);
        //        int score = 0;

        //        if (!string.IsNullOrEmpty(target))
        //        {
        //            int see = SEE(board, move, player);
        //            if (see > 0)
        //            {
        //                score += see + 10000;
        //            }
        //            else
        //            {
        //                score += see;
        //            }
        //        }

        //        if (move.To == "d4" || move.To == "d5" || move.To == "e4" || move.To == "e5")
        //        {
        //            score += 20;
        //        }

        //        return score;
        //    }

        //    private Player Opponent(Player p)
        //    {
        //        if (p == Player.White)
        //        {
        //            return Player.Black;
        //        }
        //        else
        //        {
        //            return Player.White;
        //        }
        //    }

        //    private bool IsPlayerPiece(string piece, Player player)
        //    {
        //        if (player == Player.White)
        //        {
        //            return "♙♘♗♖♕♔".Contains(piece);
        //        }
        //        else
        //        {
        //            return "♟♞♝♜♛♚".Contains(piece);
        //        }
        //    }

        //    private BoardUI CloneBoard(BoardUI original)
        //    {
        //        BoardUI copy = new BoardUI(new Canvas(), original.GetGame(), -1, original.currentPlayerOnline);
        //        for (int r = 0; r < 8; r++)
        //        {
        //            for (int c = 0; c < 8; c++)
        //            {
        //                copy.SetPieceAt(r, c, original.GetPieceAt(r, c));
        //            }
        //        }
        //        return copy;
        //    }

        //    private List<(string From, string To)> GetAllValidMoves(BoardUI board, Player player)
        //    {
        //        List<(string From, string To)> moves = new List<(string From, string To)>();
        //        for (int r1 = 0; r1 < 8; r1++)
        //        {
        //            for (int c1 = 0; c1 < 8; c1++)
        //            {
        //                string piece = board.GetPieceAt(r1, c1);
        //                if (string.IsNullOrEmpty(piece) || !IsPlayerPiece(piece, player))
        //                {
        //                    continue;
        //                }

        //                string from = $"{(char)('a' + c1)}{8 - r1}";
        //                for (int r2 = 0; r2 < 8; r2++)
        //                {
        //                    for (int c2 = 0; c2 < 8; c2++)
        //                    {
        //                        string to = $"{(char)('a' + c2)}{8 - r2}";
        //                        if (board.IsMoveValid(from, to, player))
        //                        {
        //                            moves.Add((from, to));
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        return moves;
        //    }

        //    private string BoardToString(BoardUI board)
        //    {
        //        char[] arr = new char[64];
        //        for (int r = 0; r < 8; r++)
        //        {
        //            for (int c = 0; c < 8; c++)
        //            {
        //                string piece = board.GetPieceAt(r, c);
        //                if (string.IsNullOrEmpty(piece))
        //                {
        //                    arr[r * 8 + c] = '.';
        //                }
        //                else
        //                {
        //                    arr[r * 8 + c] = piece[0];
        //                }
        //            }
        //        }
        //        return new string(arr);
        //    }
        //}
    }

}