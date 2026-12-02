using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChessBoard.Chess;

namespace ChessBoard
{
    public partial class Form1 : Form
    {
        const int squareSize = 72;

        Board board = new Board();
        Label[][] squares = new Label[8][];
        Position selected = null;
        List<Position> possibleMoves = new List<Position>();

        Color lightColor = Color.FromArgb(240, 217, 181);
        Color darkColor = Color.FromArgb(181, 136, 99);
        Color selectedColor = Color.FromArgb(246, 246, 105);
        Color moveColor = Color.FromArgb(130, 190, 90);
        Color takeColor = Color.FromArgb(215, 95, 80);

        public Form1()
        {
            InitializeComponent();
            CreateSquares();
            CreateCoordinates();
            NewGame();
        }

        private void NewGame()
        {
            board.SetupStartingPosition();
            ClearHighlights();
            ShowPieces();
        }

        // every square is a label, its Name is the coordinate (a1 ... h8)
        private void CreateSquares()
        {
            Font pieceFont = new Font("Segoe UI Symbol", 36);

            for (int row = 0; row < 8; row++)
            {
                squares[row] = new Label[8];
                for (int col = 0; col < 8; col++)
                {
                    Label square = new Label();
                    square.Name = new Position(row, col).ToString();
                    square.Size = new Size(squareSize, squareSize);
                    square.Location = new Point(col * squareSize, (7 - row) * squareSize);
                    square.BackColor = SquareColor(row, col);
                    square.ForeColor = Color.Black;
                    square.Font = pieceFont;
                    square.TextAlign = ContentAlignment.MiddleCenter;
                    square.Cursor = Cursors.Hand;
                    square.Click += Square_Click;

                    pnlBoard.Controls.Add(square);
                    squares[row][col] = square;
                }
            }
        }

        // a-h under the board, 1-8 on the left
        private void CreateCoordinates()
        {
            int left = pnlBoard.Left;
            int top = pnlBoard.Top;

            for (int i = 0; i < 8; i++)
            {
                Label letter = new Label();
                letter.Text = ((char)('a' + i)).ToString();
                letter.TextAlign = ContentAlignment.MiddleCenter;
                letter.Size = new Size(squareSize, 30);
                letter.Location = new Point(left + i * squareSize, top + 8 * squareSize);
                Controls.Add(letter);

                Label number = new Label();
                number.Text = (8 - i).ToString();
                number.TextAlign = ContentAlignment.MiddleCenter;
                number.Size = new Size(left, squareSize);
                number.Location = new Point(0, top + i * squareSize);
                Controls.Add(number);
            }
        }

        // a1 is dark
        private Color SquareColor(int row, int col)
        {
            if ((row + col) % 2 == 0) { return darkColor; }
            else { return lightColor; }
        }

        private void Square_Click(object sender, EventArgs e)
        {
            Label square = (Label)sender;
            Position clicked = new Position(square.Name);

            if (selected != null && possibleMoves.Any(p => p.IsSame(clicked)))
            {
                Piece taken = board.Move(selected, clicked);
                ClearHighlights();
                ShowPieces();

                // no check/checkmate yet, so taking the king ends the game
                if (taken is King)
                {
                    if (taken.Color == PieceColor.White) { MessageBox.Show("Черните печелят!"); }
                    else { MessageBox.Show("Белите печелят!"); }
                    NewGame();
                }
                return;
            }

            ClearHighlights();

            Piece piece = board.GetPiece(clicked);
            if (piece == null || piece.Color != board.Turn) { return; }

            selected = clicked;
            possibleMoves = board.PossibleMoves(clicked);

            squares[clicked.Row][clicked.Col].BackColor = selectedColor;
            foreach (Position move in possibleMoves)
            {
                if (board.IsEmpty(move.Row, move.Col)) { squares[move.Row][move.Col].BackColor = moveColor; }
                else { squares[move.Row][move.Col].BackColor = takeColor; }
            }
        }

        private void ClearHighlights()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    squares[row][col].BackColor = SquareColor(row, col);
                }
            }
            selected = null;
            possibleMoves = new List<Position>();
        }

        private void ShowPieces()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Piece piece = board.GetPiece(row, col);
                    if (piece == null) { squares[row][col].Text = ""; }
                    else { squares[row][col].Text = piece.Symbol; }
                }
            }

            if (board.Turn == PieceColor.White) { Text = "Шах - на ход са белите"; }
            else { Text = "Шах - на ход са черните"; }
        }
    }
}
