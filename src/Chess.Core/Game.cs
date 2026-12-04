using Chess.Core.Pieces;

namespace Chess.Core;

/// <summary>Game state and full rules: legal moves, check, checkmate, stalemate,
/// castling, en passant and promotion.</summary>
public sealed class Game
{
    private static readonly PieceType[] PromotionTypes =
        { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight };

    private readonly List<Move> _history = new();

    public Game() : this(Board.CreateStandard(), PieceColor.White) { }

    public Game(Board board, PieceColor sideToMove)
    {
        Board = board;
        CurrentTurn = sideToMove;
        UpdateStatus();
    }

    public Board Board { get; }
    public PieceColor CurrentTurn { get; private set; }
    public GameStatus Status { get; private set; }
    public Position? EnPassantTarget { get; private set; }
    public IReadOnlyList<Move> History => _history;

    public bool IsOver => Status is GameStatus.Checkmate or GameStatus.Stalemate;
    public PieceColor? Winner => Status == GameStatus.Checkmate ? CurrentTurn.Opposite() : null;

    public bool IsInCheck(PieceColor color) => Board.IsAttacked(Board.FindKing(color), color.Opposite());

    public IReadOnlyList<Move> GetLegalMoves(Position from)
    {
        var piece = Board[from];
        if (piece is null || piece.Color != CurrentTurn) return Array.Empty<Move>();

        return GeneratePseudoLegalMoves(from, piece)
            .Where(m => !LeavesOwnKingInCheck(m, piece.Color))
            .ToList();
    }

    public IReadOnlyList<Move> GetAllLegalMoves() =>
        Board.GetPieces(CurrentTurn).ToList()
             .SelectMany(x => GetLegalMoves(x.Position))
             .ToList();

    public bool TryMove(Position from, Position to, PieceType? promotion, out string error)
    {
        error = string.Empty;

        if (IsOver) { error = "The game is over."; return false; }

        var piece = Board[from];
        if (piece is null) { error = $"There is no piece on {from}."; return false; }
        if (piece.Color != CurrentTurn) { error = $"It is {CurrentTurn}'s turn."; return false; }

        var candidates = GetLegalMoves(from).Where(m => m.To == to).ToList();
        if (candidates.Count == 0) { error = $"Illegal move: {from} to {to}."; return false; }

        // Promotion produces four candidates; default to a queen
        var move = candidates.Count == 1
            ? candidates[0]
            : candidates.FirstOrDefault(m => m.Promotion == (promotion ?? PieceType.Queen));
        if (move is null) { error = $"A pawn cannot promote to a {promotion}."; return false; }

        EnPassantTarget = Apply(Board, move, EnPassantTarget);
        _history.Add(move);
        CurrentTurn = CurrentTurn.Opposite();
        UpdateStatus();
        return true;
    }

    /// <summary>Makes a move given in algebraic squares; throws if it is illegal.</summary>
    public void MakeMove(string from, string to, PieceType? promotion = null)
    {
        if (!TryMove(Position.Parse(from), Position.Parse(to), promotion, out var error))
            throw new InvalidOperationException(error);
    }

    private IEnumerable<Move> GeneratePseudoLegalMoves(Position from, Piece piece)
    {
        var pawn = piece as Pawn;

        foreach (var to in piece.GetMoves(Board, from))
        {
            if (pawn is not null && to.Row == pawn.PromotionRow)
            {
                foreach (var type in PromotionTypes) yield return new Move(from, to, type);
            }
            else
            {
                yield return new Move(from, to);
            }
        }

        // En passant
        if (pawn is not null && EnPassantTarget is { } ep
            && ep.Row == from.Row + pawn.Direction && Math.Abs(ep.Col - from.Col) == 1)
        {
            yield return new Move(from, ep);
        }

        // Castling
        if (piece is King king && !king.HasMoved && from == king.StartSquare && !Board.IsAttacked(from, king.Color.Opposite()))
        {
            foreach (var m in GetCastlingMoves(from, piece.Color)) yield return m;
        }
    }

    private IEnumerable<Move> GetCastlingMoves(Position king, PieceColor color)
    {
        var enemy = color.Opposite();

        // King side: e1 -> g1, rook h1 -> f1
        if (Board[new Position(king.Row, 7)] is Rook { HasMoved: false } kRook && kRook.Color == color
            && Board[king.Offset(0, 1)] is null && Board[king.Offset(0, 2)] is null
            && !Board.IsAttacked(king.Offset(0, 1), enemy) && !Board.IsAttacked(king.Offset(0, 2), enemy))
        {
            yield return new Move(king, king.Offset(0, 2));
        }

        // Queen side: e1 -> c1, rook a1 -> d1
        if (Board[new Position(king.Row, 0)] is Rook { HasMoved: false } qRook && qRook.Color == color
            && Board[king.Offset(0, -1)] is null && Board[king.Offset(0, -2)] is null && Board[king.Offset(0, -3)] is null
            && !Board.IsAttacked(king.Offset(0, -1), enemy) && !Board.IsAttacked(king.Offset(0, -2), enemy))
        {
            yield return new Move(king, king.Offset(0, -2));
        }
    }

    private bool LeavesOwnKingInCheck(Move move, PieceColor color)
    {
        var copy = Board.Clone();
        Apply(copy, move, EnPassantTarget);
        return copy.IsAttacked(copy.FindKing(color), color.Opposite());
    }

    /// <summary>Applies a move to a board and returns the new en passant target square.</summary>
    private static Position? Apply(Board board, Move move, Position? enPassantTarget)
    {
        var piece = board[move.From] ?? throw new InvalidOperationException("No piece to move.");

        // En passant: remove the pawn that passed by
        if (piece is Pawn && move.To == enPassantTarget && board[move.To] is null)
            board[new Position(move.From.Row, move.To.Col)] = null;

        // Castling: move the rook too
        if (piece is King && Math.Abs(move.To.Col - move.From.Col) == 2)
        {
            bool kingSide = move.To.Col > move.From.Col;
            var rookFrom = new Position(move.From.Row, kingSide ? 7 : 0);
            var rookTo = new Position(move.From.Row, kingSide ? 5 : 3);
            var rook = board[rookFrom];
            board[rookFrom] = null;
            board[rookTo] = rook;
            if (rook is not null) rook.HasMoved = true;
        }

        var placed = move.Promotion is { } type ? Piece.Create(type, piece.Color) : piece;
        board[move.From] = null;
        board[move.To] = placed;
        placed.HasMoved = true;

        bool doublePawnStep = piece is Pawn && Math.Abs(move.To.Row - move.From.Row) == 2;
        return doublePawnStep ? new Position((move.From.Row + move.To.Row) / 2, move.From.Col) : null;
    }

    private void UpdateStatus()
    {
        bool inCheck = IsInCheck(CurrentTurn);
        bool hasMoves = GetAllLegalMoves().Count > 0;

        Status = (inCheck, hasMoves) switch
        {
            (true, false) => GameStatus.Checkmate,
            (false, false) => GameStatus.Stalemate,
            (true, true) => GameStatus.Check,
            _ => GameStatus.InProgress
        };
    }
}
