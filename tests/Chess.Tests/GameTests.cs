using Chess.Core;
using Chess.Core.Pieces;

namespace Chess.Tests;

public class GameTests
{
    private static Board BoardWithKings(string whiteKing = "e1", string blackKing = "e8")
    {
        var board = new Board();
        board[whiteKing] = new King(PieceColor.White);
        board[blackKing] = new King(PieceColor.Black);
        return board;
    }

    [Fact]
    public void Starting_position_has_20_legal_moves()
    {
        var game = new Game();

        Assert.Equal(20, game.GetAllLegalMoves().Count);
        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Equal(PieceColor.White, game.CurrentTurn);
    }

    [Fact]
    public void Cannot_move_opponents_piece()
    {
        var game = new Game();

        bool ok = game.TryMove(Position.Parse("e7"), Position.Parse("e5"), null, out var error);

        Assert.False(ok);
        Assert.Contains("White", error);
    }

    [Fact]
    public void Illegal_move_is_rejected_and_turn_does_not_change()
    {
        var game = new Game();

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e2", "e5"));
        Assert.Equal(PieceColor.White, game.CurrentTurn);
    }

    [Fact]
    public void Fools_mate_ends_in_checkmate()
    {
        var game = new Game();
        game.MakeMove("f2", "f3");
        game.MakeMove("e7", "e5");
        game.MakeMove("g2", "g4");
        game.MakeMove("d8", "h4");

        Assert.Equal(GameStatus.Checkmate, game.Status);
        Assert.Equal(PieceColor.Black, game.Winner);
        Assert.True(game.IsOver);
    }

    [Fact]
    public void Stalemate_is_detected()
    {
        var board = BoardWithKings(whiteKing: "h1", blackKing: "a8");
        board["b6"] = new Queen(PieceColor.White);

        var game = new Game(board, PieceColor.Black);

        Assert.Equal(GameStatus.Stalemate, game.Status);
        Assert.Null(game.Winner);
    }

    [Fact]
    public void En_passant_captures_the_passed_pawn()
    {
        var game = new Game();
        game.MakeMove("e2", "e4");
        game.MakeMove("a7", "a6");
        game.MakeMove("e4", "e5");
        game.MakeMove("d7", "d5");

        game.MakeMove("e5", "d6");

        Assert.IsType<Pawn>(game.Board["d6"]);
        Assert.Null(game.Board["d5"]);
    }

    [Fact]
    public void Kingside_castling_moves_king_and_rook()
    {
        var board = BoardWithKings();
        board["h1"] = new Rook(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        game.MakeMove("e1", "g1");

        Assert.IsType<King>(game.Board["g1"]);
        Assert.IsType<Rook>(game.Board["f1"]);
        Assert.Null(game.Board["h1"]);
    }

    [Fact]
    public void Queenside_castling_moves_king_and_rook()
    {
        var board = BoardWithKings();
        board["a1"] = new Rook(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        game.MakeMove("e1", "c1");

        Assert.IsType<King>(game.Board["c1"]);
        Assert.IsType<Rook>(game.Board["d1"]);
    }

    [Fact]
    public void Cannot_castle_through_an_attacked_square()
    {
        var board = BoardWithKings();
        board["h1"] = new Rook(PieceColor.White);
        board["f8"] = new Rook(PieceColor.Black);   // attacks f1
        var game = new Game(board, PieceColor.White);

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e1", "g1"));
    }

    [Fact]
    public void Cannot_castle_after_king_has_moved()
    {
        var board = BoardWithKings();
        board["h1"] = new Rook(PieceColor.White);
        var game = new Game(board, PieceColor.White);
        game.MakeMove("e1", "f1");
        game.MakeMove("e8", "d8");
        game.MakeMove("f1", "e1");
        game.MakeMove("d8", "e8");

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e1", "g1"));
    }

    [Fact]
    public void Cannot_castle_out_of_check()
    {
        var board = BoardWithKings(blackKing: "a8");
        board["h1"] = new Rook(PieceColor.White);
        board["e8"] = new Rook(PieceColor.Black);   // gives check on the e-file
        var game = new Game(board, PieceColor.White);

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e1", "g1"));
    }

    [Fact]
    public void Cannot_castle_after_rook_has_moved()
    {
        var board = BoardWithKings();
        board["h1"] = new Rook(PieceColor.White);
        var game = new Game(board, PieceColor.White);
        game.MakeMove("h1", "h2");
        game.MakeMove("e8", "d8");
        game.MakeMove("h2", "h1");
        game.MakeMove("d8", "e8");

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e1", "g1"));
    }

    [Fact]
    public void Cannot_castle_away_from_the_back_rank()
    {
        var board = BoardWithKings(whiteKing: "e4", blackKing: "a8");
        board["h4"] = new Rook(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        Assert.DoesNotContain(game.GetLegalMoves(Position.Parse("e4")), m => m.To == Position.Parse("g4"));
    }

    [Fact]
    public void En_passant_is_only_allowed_right_after_the_double_step()
    {
        var game = new Game();
        game.MakeMove("e2", "e4");
        game.MakeMove("a7", "a6");
        game.MakeMove("e4", "e5");
        game.MakeMove("d7", "d5");
        game.MakeMove("h2", "h3");   // White misses the chance
        game.MakeMove("a6", "a5");

        Assert.Throws<InvalidOperationException>(() => game.MakeMove("e5", "d6"));
    }

    [Fact]
    public void Invalid_promotion_piece_is_rejected_without_exception()
    {
        var board = BoardWithKings(whiteKing: "e1", blackKing: "h7");
        board["a7"] = new Pawn(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        bool ok = game.TryMove(Position.Parse("a7"), Position.Parse("a8"), PieceType.King, out var error);

        Assert.False(ok);
        Assert.NotEmpty(error);
        Assert.IsType<Pawn>(game.Board["a7"]);
        Assert.Equal(PieceColor.White, game.CurrentTurn);
    }

    [Fact]
    public void Move_after_checkmate_is_rejected()
    {
        var game = new Game();
        game.MakeMove("f2", "f3");
        game.MakeMove("e7", "e5");
        game.MakeMove("g2", "g4");
        game.MakeMove("d8", "h4");

        Assert.False(game.TryMove(Position.Parse("a2"), Position.Parse("a3"), null, out var error));
        Assert.Contains("over", error);
    }

    [Fact]
    public void History_records_moves_in_order()
    {
        var game = new Game();
        game.MakeMove("e2", "e4");
        game.MakeMove("e7", "e5");

        Assert.Equal(new[] { "e2e4", "e7e5" }, game.History.Select(m => m.ToString()));
    }

    [Fact]
    public void Pinned_piece_has_no_legal_moves()
    {
        var board = BoardWithKings(whiteKing: "e1", blackKing: "a8");
        board["e2"] = new Bishop(PieceColor.White);
        board["e8"] = new Rook(PieceColor.Black);
        var game = new Game(board, PieceColor.White);

        Assert.Empty(game.GetLegalMoves(Position.Parse("e2")));
    }

    [Fact]
    public void King_in_check_must_escape()
    {
        var board = BoardWithKings(whiteKing: "e1", blackKing: "a8");
        board["e8"] = new Rook(PieceColor.Black);
        board["a2"] = new Pawn(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        Assert.Equal(GameStatus.Check, game.Status);
        Assert.Empty(game.GetLegalMoves(Position.Parse("a2")));        // pawn move does not help
        Assert.DoesNotContain(game.GetAllLegalMoves(), m => m.To == Position.Parse("e2")); // still on the e-file
    }

    [Theory]
    [InlineData(null, PieceType.Queen)]
    [InlineData(PieceType.Knight, PieceType.Knight)]
    [InlineData(PieceType.Rook, PieceType.Rook)]
    public void Pawn_promotes_on_last_rank(PieceType? requested, PieceType expected)
    {
        var board = BoardWithKings(whiteKing: "e1", blackKing: "h7");
        board["a7"] = new Pawn(PieceColor.White);
        var game = new Game(board, PieceColor.White);

        game.MakeMove("a7", "a8", requested);

        Assert.Equal(expected, game.Board["a8"]!.Type);
        Assert.Equal(PieceColor.White, game.Board["a8"]!.Color);
    }
}

public class MoveParserTests
{
    [Theory]
    [InlineData("e2e4")]
    [InlineData("e2 e4")]
    [InlineData("E2-E4")]
    public void Parses_simple_moves(string input)
    {
        Assert.True(MoveParser.TryParse(input, out var source, out var target, out var promotion));
        Assert.Equal("e2", source.ToString());
        Assert.Equal("e4", target.ToString());
        Assert.Null(promotion);
    }

    [Fact]
    public void Parses_promotion()
    {
        Assert.True(MoveParser.TryParse("e7e8n", out _, out _, out var promotion));
        Assert.Equal(PieceType.Knight, promotion);
    }

    [Theory]
    [InlineData("")]
    [InlineData("e9e4")]
    [InlineData("hello")]
    [InlineData("e7e8x")]
    public void Rejects_invalid_input(string input) =>
        Assert.False(MoveParser.TryParse(input, out _, out _, out _));
}
