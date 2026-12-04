namespace Chess.Core;

public enum PieceColor
{
    White,
    Black
}

public enum PieceType
{
    Pawn,
    Knight,
    Bishop,
    Rook,
    Queen,
    King
}

public enum GameStatus
{
    InProgress,
    Check,
    Checkmate,
    Stalemate
}

public static class PieceColorExtensions
{
    public static PieceColor Opposite(this PieceColor color) =>
        color == PieceColor.White ? PieceColor.Black : PieceColor.White;
}

/// <summary>A square on the board. Row 0 = rank 1, Col 0 = file a.</summary>
public readonly record struct Position(int Row, int Col)
{
    public bool IsValid => Row is >= 0 and < 8 && Col is >= 0 and < 8;

    public Position Offset(int dRow, int dCol) => new(Row + dRow, Col + dCol);

    public override string ToString() => $"{(char)('a' + Col)}{Row + 1}";

    public static bool TryParse(string? text, out Position position)
    {
        position = default;
        if (text is null || text.Length != 2) return false;

        char file = char.ToLowerInvariant(text[0]);
        char rank = text[1];
        if (file < 'a' || file > 'h' || rank < '1' || rank > '8') return false;

        position = new Position(rank - '1', file - 'a');
        return true;
    }

    public static Position Parse(string text) =>
        TryParse(text, out var p) ? p : throw new FormatException($"Invalid square '{text}'.");
}

public sealed record Move(Position From, Position To, PieceType? Promotion = null)
{
    public override string ToString()
    {
        string suffix = Promotion switch
        {
            PieceType.Queen => "q",
            PieceType.Rook => "r",
            PieceType.Bishop => "b",
            PieceType.Knight => "n",
            _ => ""
        };
        return $"{From}{To}{suffix}";
    }
}
