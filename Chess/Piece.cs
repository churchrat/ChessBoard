using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessBoard.Chess
{
    public abstract class Piece
    {
        protected PieceColor color;
        protected Position position;
        protected bool hasMoved;

        protected Piece(PieceColor color, Position position)
        {
            this.Color = color;
            this.Position = position;
            this.HasMoved = false;
        }

        public PieceColor Color
        {
            get { return color; }
            set { color = value; }
        }

        public Position Position
        {
            get { return position; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Position cannot be null.");
                position = value;
            }
        }

        public bool HasMoved
        {
            get { return hasMoved; }
            set { hasMoved = value; }
        }

        public abstract string Symbol { get; }

        public abstract List<Position> PossibleMoves(Board board);

        protected bool IsEnemy(Piece other)
        {
            return other != null && other.Color != Color;
        }

        // rook, bishop, queen - go in a line until the edge or a piece
        protected List<Position> SlidingMoves(Board board, int[,] directions)
        {
            List<Position> moves = new List<Position>();

            for (int i = 0; i < directions.GetLength(0); i++)
            {
                int row = Position.Row + directions[i, 0];
                int col = Position.Col + directions[i, 1];

                while (Position.IsOnBoard(row, col))
                {
                    Piece other = board.GetPiece(row, col);
                    if (other == null)
                    {
                        moves.Add(new Position(row, col));
                    }
                    else
                    {
                        if (IsEnemy(other)) { moves.Add(new Position(row, col)); }
                        break;
                    }
                    row += directions[i, 0];
                    col += directions[i, 1];
                }
            }
            return moves;
        }

        // king, knight - one jump to each square
        protected List<Position> StepMoves(Board board, int[,] jumps)
        {
            List<Position> moves = new List<Position>();

            for (int i = 0; i < jumps.GetLength(0); i++)
            {
                int row = Position.Row + jumps[i, 0];
                int col = Position.Col + jumps[i, 1];

                if (!Position.IsOnBoard(row, col)) { continue; }

                Piece other = board.GetPiece(row, col);
                if (other == null || IsEnemy(other))
                {
                    moves.Add(new Position(row, col));
                }
            }
            return moves;
        }

        protected static int[,] straight = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        protected static int[,] diagonal = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };
        protected static int[,] allDirections =
        {
            { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 },
            { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 }
        };
    }
}
