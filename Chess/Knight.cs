using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessBoard.Chess
{
    public class Knight : Piece
    {
        private static int[,] jumps =
        {
            { 2, 1 }, { 2, -1 }, { -2, 1 }, { -2, -1 },
            { 1, 2 }, { 1, -2 }, { -1, 2 }, { -1, -2 }
        };

        public Knight(PieceColor color, Position position) : base(color, position)
        {
        }

        public override string Symbol
        {
            get
            {
                if (Color == PieceColor.White) { return "♘"; }
                else { return "♞"; }
            }
        }

        public override List<Position> PossibleMoves(Board board)
        {
            return StepMoves(board, jumps);
        }
    }
}
