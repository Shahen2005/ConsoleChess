using Chess.ConsoleApp;
using Chess.Core;

var game = new Game();
IReadOnlyCollection<Position>? highlights = null;

Console.WriteLine("=== Console Chess ===");
PrintHelp();

while (true)
{
    BoardRenderer.Render(game.Board, highlights);
    highlights = null;

    switch (game.Status)
    {
        case GameStatus.Checkmate:
            Console.WriteLine($"Checkmate! {game.Winner} wins.");
            return;
        case GameStatus.Stalemate:
            Console.WriteLine("Stalemate. The game is a draw.");
            return;
        case GameStatus.Check:
            Console.WriteLine($"{game.CurrentTurn} is in check!");
            break;
    }

    Console.Write($"{game.CurrentTurn} to move > ");
    var line = Console.ReadLine();
    if (line is null) return;   // end of input (Ctrl+Z or a closed pipe)

    var input = line.Trim().ToLowerInvariant();
    if (input.Length == 0) continue;

    if (input is "quit" or "exit") return;

    if (input == "help")
    {
        PrintHelp();
        continue;
    }

    if (input == "history")
    {
        Console.WriteLine(game.History.Count == 0 ? "No moves yet." : string.Join(" ", game.History));
        continue;
    }

    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 2 && parts[0] == "moves")
    {
        if (!Position.TryParse(parts[1], out var square))
        {
            Console.WriteLine("Invalid square.");
            continue;
        }

        var targets = game.GetLegalMoves(square).Select(m => m.To).Distinct().ToList();
        if (targets.Count == 0)
        {
            Console.WriteLine("No legal moves from that square.");
        }
        else
        {
            highlights = targets;
            Console.WriteLine("Legal moves: " + string.Join(", ", targets));
        }
        continue;
    }

    if (!MoveParser.TryParse(input, out var source, out var target, out var promotion))
    {
        Console.WriteLine("Unknown command. Type 'help'.");
        continue;
    }

    if (!game.TryMove(source, target, promotion, out var error))
        Console.WriteLine(error);
}

static void PrintHelp()
{
    Console.WriteLine("Commands:");
    Console.WriteLine("  e2e4 or e2 e4   make a move");
    Console.WriteLine("  e7e8q           promote (q, r, b, n; queen by default)");
    Console.WriteLine("  moves e2        show legal moves for a piece");
    Console.WriteLine("  history         show moves played");
    Console.WriteLine("  help | quit");
    Console.WriteLine("White pieces are UPPERCASE, black pieces are lowercase.");
}
