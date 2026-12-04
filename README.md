# Console Chess

A two-player chess game for the console, written in **C# / .NET 8** with a clean object-oriented design and **xUnit** tests.

```
 8  r  n  b  q  k  b  n  r
 7  p  p  p  p  p  p  p  p
 6
 5
 4              P
 3
 2  P  P  P  P     P  P  P
 1  R  N  B  Q  K  B  N  R
    a  b  c  d  e  f  g  h
Black to move > e7e5
```

## Features

- All standard rules: legal move validation, check, checkmate, stalemate
- Special moves: castling (both sides), en passant, pawn promotion (queen, rook, bishop or knight)
- A move that leaves your own king in check is rejected, so pinned pieces cannot move
- `moves e2` highlights every legal move of a piece on the board
- Move history; flexible input: `e2e4`, `e2 e4`, `e2-e4`, `e7e8q`

## Design

```
src/Chess.Core        game logic (class library, no console code)
  Pieces/Piece.cs     abstract base class: Slide() and Jump() helpers, factory method
  Pieces/Pieces.cs    Pawn, Knight, Bishop, Rook, Queen, King: each overrides GetMoves()
  Board.cs            8x8 grid, deep Clone(), attack detection
  Game.cs             turns, legal moves, castling, en passant, promotion, game status
  MoveParser.cs       text input to moves
src/Chess.ConsoleApp  coloured console UI
tests/Chess.Tests     xUnit tests: Fool's mate, stalemate, castling, en passant, pins, promotion
```

OOP concepts used: abstract classes and polymorphism (each piece defines its own movement), encapsulation (`HasMoved` can only be changed by the game), a factory method, `record` / `record struct` value types, iterators with `yield return`, and separation of game logic from the UI so the rules can be unit-tested.

Legal move check: every candidate move is applied to a cloned board, and the move is rejected if the player's own king is then attacked.

## Run

```bash
git clone https://github.com/Shahen2005/ConsoleChess.git
cd ConsoleChess
dotnet run --project src/Chess.ConsoleApp
dotnet test
```
