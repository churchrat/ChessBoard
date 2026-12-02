using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessBoard.Chess
{
    public class Pawn : Piece
    {
        public Pawn(PieceColor color, Position position) : base(color, position)
        {
        }

        public override string Symbol
        {
            get
            {
                if (Color == PieceColor.White) { return "♙"; }
                else { return "♟"; }
            }
        }

        // white goes up the board, black goes down
        public int Direction
        {
            get
            {
                if (Color == PieceColor.White) { return 1; }
                else { return -1; }
            }
        }

        public int StartRow
        {
            get
            {
                if (Color == PieceColor.White) { return 1; }
                else { return 6; }
            }
        }

        public override List<Position> PossibleMoves(Board board)
        {
            List<Position> moves = new List<Position>();
            int row = Position.Row + Direction;
            int col = Position.Col;

            // forward only on empty squares
            if (Position.IsOnBoard(row, col) && board.IsEmpty(row, col))
            {
                moves.Add(new Position(row, col));

                int twoRows = Position.Row + 2 * Direction;
                if (Position.Row == StartRow && board.IsEmpty(twoRows, col))
                {
                    moves.Add(new Position(twoRows, col));
                }
            }

            // takes only diagonally
            for (int side = -1; side <= 1; side += 2)
            {
                if (Position.IsOnBoard(row, col + side) && IsEnemy(board.GetPiece(row, col + side)))
                {
                    moves.Add(new Position(row, col + side));
                }
            }
            return moves;
        }
    }
}
