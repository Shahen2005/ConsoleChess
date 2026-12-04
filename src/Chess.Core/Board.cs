using Chess.Core.Pieces;

namespace Chess.Core;

public sealed class Board
{
    private readonly Piece?[,] _squares = new Piece?[8, 8];

    public Piece? this[Position p]
    {
        get => _squares[p.Row, p.Col];
        set => _squares[p.Row, p.Col] = value;
    }

    /// <summary>Convenience indexer: board["e4"].</summary>
    public Piece? this[string square]
    {
        get => this[Position.Parse(square)];
        set => this[Position.Parse(square)] = value;
    }

    public static Board CreateStandard()
    {
        var board = new Board();
        PieceType[] backRank =
        {
            PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
            PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
        };

        for (int col = 0; col < 8; col++)
        {
            board._squares[0, col] = Piece.Create(backRank[col], PieceColor.White);
            board._squares[1, col] = new Pawn(PieceColor.White);
            board._squares[6, col] = new Pawn(PieceColor.Black);
            board._squares[7, col] = Piece.Create(backRank[col], PieceColor.Black);
        }
        return board;
    }

    /// <summary>Deep copy, used to test a move without changing the real board.</summary>
    public Board Clone()
    {
        var copy = new Board();
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                copy._squares[r, c] = _squares[r, c]?.Clone();
        return copy;
    }

    public IEnumerable<(Position Position, Piece Piece)> GetPieces(PieceColor color)
    {
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                if (_squares[r, c] is { } piece && piece.Color == color)
                    yield return (new Position(r, c), piece);
    }

    public Position FindKing(PieceColor color)
    {
        foreach (var (position, piece) in GetPieces(color))
            if (piece.Type == PieceType.King) return position;

        throw new InvalidOperationException($"{color} king is missing.");
    }

    public bool IsAttacked(Position square, PieceColor byColor) =>
        GetPieces(byColor).Any(x => x.Piece.GetAttacks(this, x.Position).Contains(square));
}
