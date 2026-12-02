using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessBoard.Chess
{
    public class Board
    {
        // squares[row][col], row 0 = 1, col 0 = a, empty square = null
        private Piece[][] squares;
        private PieceColor turn;

        public Board()
        {
            squares = new Piece[8][];
            for (int row = 0; row < 8; row++)
            {
                squares[row] = new Piece[8];
            }
            turn = PieceColor.White;
        }

        public Piece[][] Squares
        {
            get { return squares; }
        }

        public PieceColor Turn
        {
            get { return turn; }
        }

        public Piece GetPiece(int row, int col)
        {
            return squares[row][col];
        }

        public Piece GetPiece(Position position)
        {
            return squares[position.Row][position.Col];
        }

        public Piece GetPiece(string name)
        {
            return GetPiece(new Position(name));
        }

        public bool IsEmpty(int row, int col)
        {
            return squares[row][col] == null;
        }

        public void AddPiece(Piece piece)
        {
            squares[piece.Position.Row][piece.Position.Col] = piece;
        }

        public void Clear()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    squares[row][col] = null;
                }
            }
        }

        public void SetupStartingPosition()
        {
            Clear();
            turn = PieceColor.White;

            SetupBackRow(PieceColor.White, 0);
            SetupBackRow(PieceColor.Black, 7);

            for (int col = 0; col < 8; col++)
            {
                AddPiece(new Pawn(PieceColor.White, new Position(1, col)));
                AddPiece(new Pawn(PieceColor.Black, new Position(6, col)));
            }
        }

        private void SetupBackRow(PieceColor color, int row)
        {
            AddPiece(new Rook(color, new Position(row, 0)));
            AddPiece(new Knight(color, new Position(row, 1)));
            AddPiece(new Bishop(color, new Position(row, 2)));
            AddPiece(new Queen(color, new Position(row, 3)));
            AddPiece(new King(color, new Position(row, 4)));
            AddPiece(new Bishop(color, new Position(row, 5)));
            AddPiece(new Knight(color, new Position(row, 6)));
            AddPiece(new Rook(color, new Position(row, 7)));
        }

        // only the side whose turn it is can move
        public List<Position> PossibleMoves(Position from)
        {
            Piece piece = GetPiece(from);
            if (piece == null || piece.Color != turn)
            {
                return new List<Position>();
            }
            return piece.PossibleMoves(this);
        }

        // returns the taken piece or null
        public Piece Move(Position from, Position to)
        {
            if (!PossibleMoves(from).Any(p => p.IsSame(to)))
                throw new ArgumentException($"{from} -> {to} is not a possible move.");

            Piece piece = GetPiece(from);
            Piece taken = GetPiece(to);

            squares[to.Row][to.Col] = piece;
            squares[from.Row][from.Col] = null;
            piece.Position = to;
            piece.HasMoved = true;

            // pawn on the last row becomes a queen
            if (piece is Pawn && (to.Row == 7 || to.Row == 0))
            {
                Queen queen = new Queen(piece.Color, to);
                queen.HasMoved = true;
                AddPiece(queen);
            }

            if (turn == PieceColor.White) { turn = PieceColor.Black; }
            else { turn = PieceColor.White; }

            return taken;
        }
    }
}
