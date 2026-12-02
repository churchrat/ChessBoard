using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessBoard.Chess
{
    public class Position
    {
        private int row;
        private int col;

        public int Row
        {
            get { return row; }
            set
            {
                if (value < 0 || value > 7)
                    throw new ArgumentException("Row must be between 0 and 7.");
                row = value;
            }
        }

        public int Col
        {
            get { return col; }
            set
            {
                if (value < 0 || value > 7)
                    throw new ArgumentException("Col must be between 0 and 7.");
                col = value;
            }
        }

        // row 0 = 1, row 7 = 8, col 0 = a, col 7 = h
        public Position(int row, int col)
        {
            this.Row = row;
            this.Col = col;
        }

        // "e4" -> row 3, col 4 (the name of the label)
        public Position(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length != 2)
                throw new ArgumentException("Square name must look like e4.");
            this.Col = name[0] - 'a';
            this.Row = name[1] - '1';
        }

        public static bool IsOnBoard(int row, int col)
        {
            return row >= 0 && row <= 7 && col >= 0 && col <= 7;
        }

        public bool IsSame(Position other)
        {
            return other != null && Row == other.Row && Col == other.Col;
        }

        public override string ToString()
        {
            return $"{(char)('a' + Col)}{Row + 1}";
        }
    }
}
