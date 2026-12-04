namespace Chess.Core;

/// <summary>Parses moves like "e2e4", "e2 e4", "e2-e4" or "e7e8q" (promotion).</summary>
public static class MoveParser
{
    public static bool TryParse(string? input, out Position from, out Position to, out PieceType? promotion)
    {
        from = default;
        to = default;
        promotion = null;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var s = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        if (s.Length is not (4 or 5)) return false;

        if (!Position.TryParse(s[..2], out from) || !Position.TryParse(s[2..4], out to))
            return false;

        if (s.Length == 5)
        {
            promotion = s[4] switch
            {
                'q' => PieceType.Queen,
                'r' => PieceType.Rook,
                'b' => PieceType.Bishop,
                'n' => PieceType.Knight,
                _ => null
            };
            if (promotion is null) return false;
        }
        return true;
    }
}
