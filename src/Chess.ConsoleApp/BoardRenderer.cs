using Chess.Core;

namespace Chess.ConsoleApp;

public static class BoardRenderer
{
    public static void Render(Board board, IReadOnlyCollection<Position>? highlights = null)
    {
        Console.WriteLine();
        for (int row = 7; row >= 0; row--)
        {
            Console.Write($" {row + 1} ");
            for (int col = 0; col < 8; col++)
            {
                var pos = new Position(row, col);
                bool lightSquare = (row + col) % 2 == 1;

                Console.BackgroundColor = highlights?.Contains(pos) == true
                    ? ConsoleColor.DarkGreen
                    : lightSquare ? ConsoleColor.DarkYellow : ConsoleColor.DarkRed;

                var piece = board[pos];
                Console.ForegroundColor = piece?.Color == PieceColor.White ? ConsoleColor.White : ConsoleColor.Black;
                Console.Write($" {piece?.Symbol ?? ' '} ");
                Console.ResetColor();
            }
            Console.WriteLine();
        }
        Console.WriteLine("    a  b  c  d  e  f  g  h");
        Console.WriteLine();
    }
}
