namespace Chess.Core.Pieces;

/// <summary>
/// Base class for all pieces. Each subclass knows how it moves (polymorphism);
/// rules that depend on the whole game (check, castling, en passant) live in <see cref="Game"/>.
/// </summary>
public abstract class Piece
{
    protected Piece(PieceColor color) => Color = color;

    public PieceColor Color { get; }
    public bool HasMoved { get; internal set; }

    public abstract PieceType Type { get; }
    protected abstract char Letter { get; }

    /// <summary>Uppercase for White, lowercase for Black (FEN style).</summary>
    public char Symbol => Color == PieceColor.White ? Letter : char.ToLowerInvariant(Letter);

    /// <summary>Squares this piece can move to, ignoring whether its own king is left in check.</summary>
    public abstract IEnumerable<Position> GetMoves(Board board, Position from);

    /// <summary>Squares this piece attacks. Same as moves for every piece except the pawn.</summary>
    public virtual IEnumerable<Position> GetAttacks(Board board, Position from) => GetMoves(board, from);

    public Piece Clone() => (Piece)MemberwiseClone();

    public static Piece Create(PieceType type, PieceColor color) => type switch
    {
        PieceType.Pawn => new Pawn(color),
        PieceType.Knight => new Knight(color),
        PieceType.Bishop => new Bishop(color),
        PieceType.Rook => new Rook(color),
        PieceType.Queen => new Queen(color),
        PieceType.King => new King(color),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    /// <summary>Moves along each direction until the edge, a friendly piece, or a capture.</summary>
    protected IEnumerable<Position> Slide(Board board, Position from, params (int dRow, int dCol)[] directions)
    {
        foreach (var (dRow, dCol) in directions)
        {
            var p = from.Offset(dRow, dCol);
            while (p.IsValid)
            {
                var target = board[p];
                if (target is null)
                {
                    yield return p;
                }
                else
                {
                    if (target.Color != Color) yield return p;
                    break;
                }
                p = p.Offset(dRow, dCol);
            }
        }
    }

    /// <summary>Single-step moves to fixed offsets (knight, king).</summary>
    protected IEnumerable<Position> Jump(Board board, Position from, params (int dRow, int dCol)[] offsets)
    {
        foreach (var (dRow, dCol) in offsets)
        {
            var p = from.Offset(dRow, dCol);
            if (!p.IsValid) continue;
            var target = board[p];
            if (target is null || target.Color != Color) yield return p;
        }
    }

    protected static readonly (int, int)[] Straight = { (1, 0), (-1, 0), (0, 1), (0, -1) };
    protected static readonly (int, int)[] Diagonal = { (1, 1), (1, -1), (-1, 1), (-1, -1) };
    protected static readonly (int, int)[] AllDirections = Straight.Concat(Diagonal).ToArray();
}
