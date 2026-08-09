using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using chess.UI.Controls;
using ChessDotNet;

namespace chess.Engine
{
    public class ChessAiEngine
    {
        private readonly BoardUI boardUI;
        private readonly Player aiPlayer;

    
        public int maxDepth = 8;

        public int timeLimitMs = 5000;

        private const int MATE_SCORE = 1000000;
        private const int INF = int.MaxValue - 1000;

        private Dictionary<string, (int depth, int score, int flag)> transpositionTable = new Dictionary<string, (int depth, int score, int flag)>();

       
        private (string From, string To)?[,] killerMoves = new (string From, string To)?[64, 2];
        private Dictionary<string, int> historyHeuristic = new Dictionary<string, int>();

        private Stopwatch searchClock = new Stopwatch();

        private static readonly Dictionary<string, int> PieceValues = new Dictionary<string, int>()
        {
            {"♙", 100}, {"♟", 100},
            {"♘", 320}, {"♞", 320},
            {"♗", 330}, {"♝", 330},
            {"♖", 500}, {"♜", 500},
            {"♕", 900}, {"♛", 900},
            {"♔", 20000}, {"♚", 20000}
        };

        // ---------------------------------------------------------------
        // Piece-Square Tables (PeSTO-style, White's perspective).
        // Row 0 = rank 8, Row 7 = rank 1. Column 0 = file a, Column 7 = file h.
        // For Black pieces the table is mirrored vertically (row -> 7-row).
        // ---------------------------------------------------------------
        private static readonly int[,] PawnMG = {
            {0,0,0,0,0,0,0,0},
            {98,134,61,95,68,126,34,-11},
            {-6,7,26,31,65,56,25,-20},
            {-14,13,6,21,23,12,17,-23},
            {-27,-2,-5,12,17,6,10,-25},
            {-26,-4,-4,-10,3,3,33,-12},
            {-35,-1,-20,-23,-15,24,38,-22},
            {0,0,0,0,0,0,0,0}
        };
        private static readonly int[,] PawnEG = {
            {0,0,0,0,0,0,0,0},
            {178,173,158,134,147,132,165,187},
            {94,100,85,67,56,53,82,84},
            {32,24,13,5,-2,4,17,17},
            {13,9,-3,-7,-7,-8,3,-1},
            {4,7,-6,1,0,-5,-1,-8},
            {13,8,8,10,13,0,2,-7},
            {0,0,0,0,0,0,0,0}
        };
        private static readonly int[,] KnightPST = {
            {-167,-89,-34,-49,61,-97,-15,-107},
            {-73,-41,72,36,23,62,7,-17},
            {-47,60,37,65,84,129,73,44},
            {-9,17,19,53,37,69,18,22},
            {-13,4,16,13,28,19,21,-8},
            {-23,-9,12,10,19,17,25,-16},
            {-29,-53,-12,-3,-1,18,-14,-19},
            {-105,-21,-58,-33,-17,-28,-19,-23}
        };
        private static readonly int[,] BishopPST = {
            {-29,4,-82,-37,-25,-42,7,-8},
            {-26,16,-18,-13,30,59,18,-47},
            {-16,37,43,40,35,50,37,-2},
            {-4,5,19,50,37,37,7,-2},
            {-6,13,13,26,34,12,10,4},
            {0,15,15,15,14,27,18,10},
            {4,15,16,0,7,21,33,1},
            {-33,-3,-14,-21,-13,-12,-39,-21}
        };
        private static readonly int[,] RookPST = {
            {32,42,32,51,63,9,31,43},
            {27,32,58,62,80,67,26,44},
            {-5,19,26,36,17,45,61,16},
            {-24,-11,7,26,24,35,-8,-20},
            {-36,-26,-12,-1,9,-7,6,-23},
            {-45,-25,-16,-17,3,0,-5,-33},
            {-44,-16,-20,-9,-1,11,-6,-71},
            {-19,-13,1,17,16,7,-37,-26}
        };
        private static readonly int[,] QueenPST = {
            {-28,0,29,12,59,44,43,45},
            {-24,-39,-5,1,-16,57,28,54},
            {-13,-17,7,8,29,56,47,57},
            {-27,-27,-16,-16,-1,17,-2,1},
            {-9,-26,-9,-10,-2,-4,3,-3},
            {-14,2,-11,-2,-5,2,14,5},
            {-35,-8,11,2,8,15,-3,1},
            {-1,-18,-9,10,-15,-25,-31,-50}
        };
        private static readonly int[,] KingMG = {
            {-65,23,16,-15,-56,-34,2,13},
            {29,-1,-20,-7,-8,-4,-38,-29},
            {-9,24,2,-16,-20,6,22,-22},
            {-17,-20,-12,-27,-30,-25,-14,-36},
            {-49,-1,-27,-39,-46,-44,-33,-51},
            {-14,-14,-22,-46,-44,-30,-15,-27},
            {1,7,-8,-64,-43,-16,9,8},
            {-15,36,12,-54,8,-28,24,14}
        };
        private static readonly int[,] KingEG = {
            {-74,-35,-18,-18,-11,15,4,-17},
            {-12,17,14,17,17,38,23,11},
            {10,17,23,15,20,45,44,13},
            {-8,22,24,27,26,33,26,3},
            {-18,-4,21,24,27,23,9,-11},
            {-19,-3,11,21,23,16,7,-9},
            {-27,-11,4,13,14,4,-5,-17},
            {-53,-34,-21,-11,-28,-14,-24,-43}
        };

        public ChessAiEngine(BoardUI boardUI, Player aiPlayer)
        {
            this.boardUI = boardUI;
            this.aiPlayer = aiPlayer;
        }

        // -----------------------------------------------------------------
        // Lightweight, WPF-free board representation used ONLY during search.
        // No Canvas/TextBlock/Rectangle here, so it can be freely created,
        // cloned, and mutated on a background thread without touching the UI.
        // -----------------------------------------------------------------
        private class SearchBoard
        {
            private readonly string[,] pieces = new string[8, 8];
            public ChessGame Game { get; private set; }
            public Player currentPlayer;
            public string currentPlayerOnline;

            public SearchBoard(string fen, string[,] initialPieces, string currentPlayerOnline)
            {
                Game = new ChessGame(fen);
                currentPlayer = Game.WhoseTurn;
                this.currentPlayerOnline = currentPlayerOnline;
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        pieces[r, c] = initialPieces[r, c];
                    }
                }
            }

            public string GetPieceAt(int r, int c) => pieces[r, c] ?? "";

            public void SetPieceAt(int r, int c, string piece) => pieces[r, c] = piece;

            public bool IsMoveValid(string from, string to, Player player)
            {
                return Game.IsValidMove(new Move(from, to, player));
            }

            public bool TryMove(string from, string to, string currentPlayerOnlineParam)
            {
                if (!string.IsNullOrEmpty(currentPlayerOnlineParam))
                {
                    var (fr, fc) = FromSquare(from);
                    string pieceToMove = GetPieceAt(fr, fc);
                    if (string.IsNullOrEmpty(pieceToMove)) return false;

                    bool isPieceWhite = "♙♘♗♖♕♔".Contains(pieceToMove);
                    bool isPlayerWhite = currentPlayerOnlineParam.Equals("white", StringComparison.OrdinalIgnoreCase);
                    if (isPieceWhite != isPlayerWhite) return false;
                }

                if (!IsMoveValid(from, to, currentPlayer)) return false;

                Game.MakeMove(new Move(from, to, currentPlayer), true);

                var (fromR, fromC) = FromSquare(from);
                var (toR, toC) = FromSquare(to);
                string movingPiece = GetPieceAt(fromR, fromC);

                // Keep the material array in sync with promotions: if a pawn reaches the
                // last rank, ChessDotNet's default MakeMove promotes it to a queen, so we
                // mirror that here — otherwise EvaluateBoard would keep scoring it as a pawn.
                bool isPawn = movingPiece == "♙" || movingPiece == "♟";
                bool reachedLastRank = toR == 0 || toR == 7;
                if (isPawn && reachedLastRank)
                {
                    movingPiece = (currentPlayer == Player.White) ? "♕" : "♛";
                }

                SetPieceAt(toR, toC, movingPiece);
                SetPieceAt(fromR, fromC, "");

                currentPlayer = (currentPlayer == Player.White) ? Player.Black : Player.White;
                return true;
            }

            public string BoardToFEN() => Game.GetFen();

            public SearchBoard Clone()
            {
                return new SearchBoard(BoardToFEN(), pieces, currentPlayerOnline);
            }

            private (int row, int col) FromSquare(string square)
            {
                int col = square[0] - 'a';
                int row = 8 - (square[1] - '0');
                return (row, col);
            }
        }

        // -----------------------------------------------------------------
        // Root search entry point: fully async, never blocks the UI thread.
        //
        // Everything up to (and not including) the `await Task.Run(...)` line runs
        // synchronously on the calling thread — that's the ONLY safe place to read
        // the real, WPF-owned `boardUI`. Once we hand off to Task.Run, the search
        // works exclusively on the WPF-free SearchBoard snapshot.
        // -----------------------------------------------------------------
        public async Task<string> GetBestMove(string fen = "", int depthOverride = 0)
        {
            string rootFen = string.IsNullOrEmpty(fen) ? boardUI.BoardToFEN() : fen;

            string[,] snapshotPieces = new string[8, 8];
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    snapshotPieces[r, c] = boardUI.GetPieceAt(r, c);
                }
            }

            SearchBoard rootBoard = new SearchBoard(rootFen, snapshotPieces, boardUI.currentPlayerOnline);
            int effectiveMaxDepth = depthOverride > 0 ? depthOverride : maxDepth;

            return await Task.Run(() => RunSearch(rootBoard, effectiveMaxDepth)).ConfigureAwait(false);
        }

        // The actual CPU-bound iterative-deepening search. Runs entirely on a
        // background thread pool thread — safe because SearchBoard has zero UI ties.
        private string RunSearch(SearchBoard rootBoard, int effectiveMaxDepth)
        {
            transpositionTable.Clear();
            Array.Clear(killerMoves, 0, killerMoves.Length);
            historyHeuristic.Clear();

            searchClock.Restart();

            string bestMove = null;
            List<(string From, string To)> rootMoves = GetAllValidMoves(rootBoard, aiPlayer);

            if (rootMoves.Count == 0)
            {
                // No legal moves for the AI: checkmate or stalemate, nothing to play.
                return null;
            }

            for (int depth = 1; depth <= effectiveMaxDepth; depth++)
            {
                if (TimeIsUp()) break;

                (string From, string To)? currentBest = null;
                int bestScore = -INF;

                List<(string From, string To)> moves = new List<(string From, string To)>(rootMoves);
                OrderMoves(rootBoard, moves, aiPlayer, depth);

                foreach (var move in moves)
                {
                    if (TimeIsUp()) break;

                    int seeBefore = SEE(rootBoard, move, aiPlayer);
                    if (seeBefore < -50)
                    {
                        continue;
                    }

                    SearchBoard temp = CloneBoard(rootBoard);
                    temp.TryMove(move.From, move.To, rootBoard.currentPlayerOnline);

                    int score = MiniMax(temp, depth - 1, -INF, INF, false);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        currentBest = move;
                    }
                }

                // Only commit this depth's result if the search for it actually completed
                // (or at least found a candidate) — avoids returning a half-searched, biased move.
                if (currentBest != null)
                {
                    bestMove = currentBest.Value.From + currentBest.Value.To;
                }

                // If we already found a forced mate, no need to search deeper.
                if (Math.Abs(bestScore) >= MATE_SCORE - 1000)
                {
                    break;
                }
            }

            // Fallback: if somehow nothing was ever set (e.g. time ran out on depth 1
            // before evaluating the first move), just play the first legal move.
            if (bestMove == null)
            {
                bestMove = rootMoves[0].From + rootMoves[0].To;
            }

            return bestMove;
        }

        private bool TimeIsUp()
        {
            return searchClock.ElapsedMilliseconds >= timeLimitMs;
        }

        private int MiniMax(SearchBoard board, int depth, int alpha, int beta, bool maximizing)
        {
            if ((depth & 31) == 0 && TimeIsUp())
            {
                // Bail out gracefully with a static evaluation if we run out of time mid-search.
                return EvaluateBoard(board);
            }

            string turnFlag = maximizing ? "1" : "0";
            string boardKey = BoardToString(board) + turnFlag;

            if (transpositionTable.TryGetValue(boardKey, out var entry))
            {
                if (entry.depth >= depth)
                {
                    if (entry.flag == 0)
                    {
                        return entry.score;
                    }
                    if (entry.flag == 1)
                    {
                        alpha = Math.Max(alpha, entry.score);
                    }
                    if (entry.flag == 2)
                    {
                        beta = Math.Min(beta, entry.score);
                    }
                    if (alpha >= beta)
                    {
                        return entry.score;
                    }
                }
            }

            Player currentPlayer = maximizing ? aiPlayer : Opponent(aiPlayer);
            List<(string From, string To)> moves = GetAllValidMoves(board, currentPlayer);

            if (moves.Count == 0)
            {
                return TerminalScore(board, currentPlayer, maximizing, depth);
            }

            if (depth == 0)
            {
                return Quiescence(board, alpha, beta, maximizing);
            }

            OrderMoves(board, moves, currentPlayer, depth);

            int originalAlpha = alpha;
            int bestValue = maximizing ? -INF : INF;

            foreach (var move in moves)
            {
                int see = SEE(board, move, currentPlayer);
                bool isCapture = !string.IsNullOrEmpty(board.GetPieceAt(RowOf(move.To), ColOf(move.To)));

                if (!isCapture && see < -150)
                {
                    continue;
                }

                SearchBoard temp = CloneBoard(board);
                temp.TryMove(move.From, move.To, board.currentPlayerOnline);

                bool nextMaximizing = !maximizing;
                int eval = MiniMax(temp, depth - 1, alpha, beta, nextMaximizing);

                if (maximizing)
                {
                    if (eval > bestValue) bestValue = eval;
                    alpha = Math.Max(alpha, eval);
                }
                else
                {
                    if (eval < bestValue) bestValue = eval;
                    beta = Math.Min(beta, eval);
                }

                if (beta <= alpha)
                {
                    if (!isCapture)
                    {
                        RecordKiller(depth, move);
                        BumpHistory(move, depth);
                    }
                    break;
                }
            }

            int flag;
            if (bestValue <= originalAlpha) flag = 2;
            else if (bestValue >= beta) flag = 1;
            else flag = 0;

            transpositionTable[boardKey] = (depth, bestValue, flag);

            return bestValue;
        }

        // Mate/stalemate scoring. `depth` is the remaining search depth at the node where
        // the side to move has no legal moves — used so that shorter mates score higher.
        private int TerminalScore(SearchBoard board, Player playerToMove, bool maximizing, int depth)
        {
            bool inCheck = IsKingInCheck(board, playerToMove);

            if (!inCheck)
            {
                return 0; // Stalemate = draw.
            }

            if (maximizing)
            {
                return -(MATE_SCORE - (maxDepth - depth));
            }
            else
            {
                return (MATE_SCORE - (maxDepth - depth));
            }
        }

        private int Quiescence(SearchBoard board, int alpha, int beta, bool maximizing)
        {
            if (TimeIsUp())
            {
                return EvaluateBoard(board);
            }

            Player currentPlayer = maximizing ? aiPlayer : Opponent(aiPlayer);

            List<(string From, string To)> allMoves = GetAllValidMoves(board, currentPlayer);
            if (allMoves.Count == 0)
            {
                return TerminalScore(board, currentPlayer, maximizing, 0);
            }

            int standPat = EvaluateBoard(board);

            if (maximizing)
            {
                if (standPat >= beta) return beta;
                if (standPat > alpha) alpha = standPat;
            }
            else
            {
                if (standPat <= alpha) return alpha;
                if (standPat < beta) beta = standPat;
            }

            List<(string From, string To)> captureMoves = new List<(string From, string To)>();
            foreach (var mv in allMoves)
            {
                if (!string.IsNullOrEmpty(board.GetPieceAt(RowOf(mv.To), ColOf(mv.To))))
                {
                    captureMoves.Add(mv);
                }
            }
            OrderMoves(board, captureMoves, currentPlayer, 0);

            foreach (var move in captureMoves)
            {
                int see = SEE(board, move, currentPlayer);
                if (see < 0) continue;

                SearchBoard temp = CloneBoard(board);
                temp.TryMove(move.From, move.To, board.currentPlayerOnline);

                bool nextMaximizing = !maximizing;
                int score = Quiescence(temp, alpha, beta, nextMaximizing);

                if (maximizing)
                {
                    if (score >= beta) return beta;
                    if (score > alpha) alpha = score;
                }
                else
                {
                    if (score <= alpha) return alpha;
                    if (score < beta) beta = score;
                }
            }

            return maximizing ? alpha : beta;
        }

        // -----------------------------------------------------------------
        // Static Exchange Evaluation.
        // -----------------------------------------------------------------
        private int SEE(SearchBoard board, (string From, string To) move, Player attacker)
        {
            int tr = RowOf(move.To), tc = ColOf(move.To);
            int fr = RowOf(move.From), fc = ColOf(move.From);

            string targetPiece = board.GetPieceAt(tr, tc);
            string attackerPiece = board.GetPieceAt(fr, fc);

            if (string.IsNullOrEmpty(attackerPiece)) return 0;

            if (string.IsNullOrEmpty(targetPiece))
            {
                return -GetHangingPenalty(board, move.To, attacker);
            }

            int capturedValue = GetPieceValue(targetPiece);

            SearchBoard temp = CloneBoard(board);
            temp.TryMove(move.From, move.To, board.currentPlayerOnline);

            int recaptureGain = SEESquare(temp, move.To, Opponent(attacker));

            return capturedValue - recaptureGain;
        }

        private int SEESquare(SearchBoard board, string square, Player attacker)
        {
            List<(string From, string To)> attackerMoves = GetAllValidMoves(board, attacker);
            (string From, string To)? cheapest = null;
            int cheapestVal = int.MaxValue;

            foreach (var mv in attackerMoves)
            {
                if (mv.To != square) continue;
                string p = board.GetPieceAt(RowOf(mv.From), ColOf(mv.From));
                int v = GetPieceValue(p);
                if (v < cheapestVal)
                {
                    cheapestVal = v;
                    cheapest = mv;
                }
            }

            if (cheapest == null) return 0;

            string target = board.GetPieceAt(RowOf(square), ColOf(square));
            if (string.IsNullOrEmpty(target)) return 0;

            int captured = GetPieceValue(target);

            SearchBoard temp = CloneBoard(board);
            temp.TryMove(cheapest.Value.From, cheapest.Value.To, board.currentPlayerOnline);

            int recapture = SEESquare(temp, square, Opponent(attacker));
            return Math.Max(0, captured - recapture);
        }

        private int GetHangingPenalty(SearchBoard board, string square, Player owner)
        {
            string piece = board.GetPieceAt(RowOf(square), ColOf(square));
            if (string.IsNullOrEmpty(piece)) return 0;

            Player opp = Opponent(owner);
            int attackGain = SEESquare(board, square, opp);
            int defenseGain = SEESquare(board, square, owner);

            return Math.Max(0, attackGain - defenseGain);
        }

        private int GetPieceValue(string piece)
        {
            if (string.IsNullOrEmpty(piece)) return 0;
            return PieceValues.TryGetValue(piece, out int v) ? v : 0;
        }

        // -----------------------------------------------------------------
        // Real evaluation function: material + piece-square tables,
        // interpolated between middlegame and endgame by game phase.
        // -----------------------------------------------------------------
        private int EvaluateBoard(SearchBoard board)
        {
            int mgScore = 0;
            int egScore = 0;
            int phase = 0;

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string piece = board.GetPieceAt(r, c);
                    if (string.IsNullOrEmpty(piece)) continue;

                    bool isWhite = "♙♘♗♖♕♔".Contains(piece);
                    int pstRow = isWhite ? r : 7 - r;

                    int mgVal, egVal, phaseWeight;
                    GetPstAndPhase(piece, pstRow, c, out mgVal, out egVal, out phaseWeight);

                    int baseValue = GetPieceValue(piece);
                    int sign = isWhite ? 1 : -1;

                    mgScore += sign * (baseValue + mgVal);
                    egScore += sign * (baseValue + egVal);
                    phase += phaseWeight;
                }
            }

            phase = Math.Min(phase, 24);
            int interpolated = (mgScore * phase + egScore * (24 - phase)) / 24;

            int aiMobility = GetAllValidMoves(board, aiPlayer).Count;
            int oppMobility = GetAllValidMoves(board, Opponent(aiPlayer)).Count;
            int mobilityScore = (aiMobility - oppMobility) * 4;

            int whitePerspective = interpolated;
            int aiPerspective = (aiPlayer == Player.White) ? whitePerspective : -whitePerspective;

            return aiPerspective + mobilityScore;
        }

        private void GetPstAndPhase(string piece, int pstRow, int col, out int mgVal, out int egVal, out int phaseWeight)
        {
            char p = char.ToUpperInvariant(NormalizePiece(piece));
            switch (p)
            {
                case 'P':
                    mgVal = PawnMG[pstRow, col];
                    egVal = PawnEG[pstRow, col];
                    phaseWeight = 0;
                    break;
                case 'N':
                    mgVal = egVal = KnightPST[pstRow, col];
                    phaseWeight = 1;
                    break;
                case 'B':
                    mgVal = egVal = BishopPST[pstRow, col];
                    phaseWeight = 1;
                    break;
                case 'R':
                    mgVal = egVal = RookPST[pstRow, col];
                    phaseWeight = 2;
                    break;
                case 'Q':
                    mgVal = egVal = QueenPST[pstRow, col];
                    phaseWeight = 4;
                    break;
                case 'K':
                    mgVal = KingMG[pstRow, col];
                    egVal = KingEG[pstRow, col];
                    phaseWeight = 0;
                    break;
                default:
                    mgVal = egVal = 0;
                    phaseWeight = 0;
                    break;
            }
        }

        private char NormalizePiece(string piece)
        {
            switch (piece)
            {
                case "♙": case "♟": return 'P';
                case "♘": case "♞": return 'N';
                case "♗": case "♝": return 'B';
                case "♖": case "♜": return 'R';
                case "♕": case "♛": return 'Q';
                case "♔": case "♚": return 'K';
                default: return ' ';
            }
        }

        // -----------------------------------------------------------------
        // Manual check detection, needed to tell checkmate apart from
        // stalemate when a side has zero moves.
        // -----------------------------------------------------------------
        private bool IsKingInCheck(SearchBoard board, Player player)
        {
            (int r, int c)? kingPos = FindKing(board, player);
            if (kingPos == null) return false;
            return IsSquareAttacked(board, kingPos.Value.r, kingPos.Value.c, Opponent(player));
        }

        private (int r, int c)? FindKing(SearchBoard board, Player player)
        {
            string kingGlyph = player == Player.White ? "♔" : "♚";
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (board.GetPieceAt(r, c) == kingGlyph) return (r, c);
                }
            }
            return null;
        }

        private static readonly (int dr, int dc)[] KnightOffsets =
        {
            (-2,-1),(-2,1),(-1,-2),(-1,2),(1,-2),(1,2),(2,-1),(2,1)
        };
        private static readonly (int dr, int dc)[] DiagonalDirs = { (-1, -1), (-1, 1), (1, -1), (1, 1) };
        private static readonly (int dr, int dc)[] StraightDirs = { (-1, 0), (1, 0), (0, -1), (0, 1) };
        private static readonly (int dr, int dc)[] KingOffsets =
        {
            (-1,-1),(-1,0),(-1,1),(0,-1),(0,1),(1,-1),(1,0),(1,1)
        };

        private bool IsSquareAttacked(SearchBoard board, int r, int c, Player byPlayer)
        {
            bool byWhite = byPlayer == Player.White;

            string pawnGlyph = byWhite ? "♙" : "♟";
            int pawnRow = byWhite ? r + 1 : r - 1;
            foreach (int dc in new[] { -1, 1 })
            {
                int pc = c + dc;
                if (InBounds(pawnRow, pc) && board.GetPieceAt(pawnRow, pc) == pawnGlyph) return true;
            }

            string knightGlyph = byWhite ? "♘" : "♞";
            foreach (var (dr, dc) in KnightOffsets)
            {
                int nr = r + dr, nc = c + dc;
                if (InBounds(nr, nc) && board.GetPieceAt(nr, nc) == knightGlyph) return true;
            }

            string kingGlyph = byWhite ? "♔" : "♚";
            foreach (var (dr, dc) in KingOffsets)
            {
                int nr = r + dr, nc = c + dc;
                if (InBounds(nr, nc) && board.GetPieceAt(nr, nc) == kingGlyph) return true;
            }

            string bishopGlyph = byWhite ? "♗" : "♝";
            string queenGlyph = byWhite ? "♕" : "♛";
            foreach (var (dr, dc) in DiagonalDirs)
            {
                int nr = r + dr, nc = c + dc;
                while (InBounds(nr, nc))
                {
                    string p = board.GetPieceAt(nr, nc);
                    if (!string.IsNullOrEmpty(p))
                    {
                        if (p == bishopGlyph || p == queenGlyph) return true;
                        break;
                    }
                    nr += dr; nc += dc;
                }
            }

            string rookGlyph = byWhite ? "♖" : "♜";
            foreach (var (dr, dc) in StraightDirs)
            {
                int nr = r + dr, nc = c + dc;
                while (InBounds(nr, nc))
                {
                    string p = board.GetPieceAt(nr, nc);
                    if (!string.IsNullOrEmpty(p))
                    {
                        if (p == rookGlyph || p == queenGlyph) return true;
                        break;
                    }
                    nr += dr; nc += dc;
                }
            }

            return false;
        }

        private bool InBounds(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;

        // -----------------------------------------------------------------
        // Move ordering.
        // -----------------------------------------------------------------
        private void OrderMoves(SearchBoard board, List<(string From, string To)> moves, Player player, int depth)
        {
            moves.Sort((a, b) => MoveScore(board, b, player, depth).CompareTo(MoveScore(board, a, player, depth)));
        }

        private int MoveScore(SearchBoard board, (string From, string To) move, Player player, int depth)
        {
            string target = board.GetPieceAt(RowOf(move.To), ColOf(move.To));
            int score = 0;

            if (!string.IsNullOrEmpty(target))
            {
                int see = SEE(board, move, player);
                score += see > 0 ? see + 100000 : see;
            }
            else
            {
                int killerIndex = Math.Min(depth, 63);
                if (killerMoves[killerIndex, 0] == move) score += 90000;
                else if (killerMoves[killerIndex, 1] == move) score += 80000;

                string histKey = move.From + move.To;
                if (historyHeuristic.TryGetValue(histKey, out int h)) score += h;
            }

            if (move.To == "d4" || move.To == "d5" || move.To == "e4" || move.To == "e5")
            {
                score += 20;
            }

            return score;
        }

        private void RecordKiller(int depth, (string From, string To) move)
        {
            int idx = Math.Min(depth, 63);
            if (killerMoves[idx, 0] != move)
            {
                killerMoves[idx, 1] = killerMoves[idx, 0];
                killerMoves[idx, 0] = move;
            }
        }

        private void BumpHistory((string From, string To) move, int depth)
        {
            string key = move.From + move.To;
            historyHeuristic.TryGetValue(key, out int cur);
            historyHeuristic[key] = cur + depth * depth;
        }

        // -----------------------------------------------------------------
        // Helpers.
        // -----------------------------------------------------------------
        private Player Opponent(Player p) => p == Player.White ? Player.Black : Player.White;

        private bool IsPlayerPiece(string piece, Player player)
        {
            return player == Player.White ? "♙♘♗♖♕♔".Contains(piece) : "♟♞♝♜♛♚".Contains(piece);
        }

        private int RowOf(string square) => 8 - (square[1] - '0');
        private int ColOf(string square) => square[0] - 'a';

        private SearchBoard CloneBoard(SearchBoard original) => original.Clone();

        private List<(string From, string To)> GetAllValidMoves(SearchBoard board, Player player)
        {
            List<(string From, string To)> moves = new List<(string From, string To)>();
            for (int r1 = 0; r1 < 8; r1++)
            {
                for (int c1 = 0; c1 < 8; c1++)
                {
                    string piece = board.GetPieceAt(r1, c1);
                    if (string.IsNullOrEmpty(piece) || !IsPlayerPiece(piece, player)) continue;

                    string from = $"{(char)('a' + c1)}{8 - r1}";
                    for (int r2 = 0; r2 < 8; r2++)
                    {
                        for (int c2 = 0; c2 < 8; c2++)
                        {
                            string to = $"{(char)('a' + c2)}{8 - r2}";
                            if (board.IsMoveValid(from, to, player))
                            {
                                moves.Add((from, to));
                            }
                        }
                    }
                }
            }
            return moves;
        }

        private string BoardToString(SearchBoard board)
        {
            char[] arr = new char[64];
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string piece = board.GetPieceAt(r, c);
                    arr[r * 8 + c] = string.IsNullOrEmpty(piece) ? '.' : piece[0];
                }
            }
            return new string(arr);
        }
    }
}