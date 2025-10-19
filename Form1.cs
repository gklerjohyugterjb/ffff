using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Saper_vs
{
    public partial class Form1 : Form
    {
        private const int Width = 10;
        private const int Height = 10;
        private const int NumofBombs = 20;

        private int opened = 0;

        private Values[,] field = new Values[Width+2, Height+2];
        Graphics g;

        public enum Values
        {
            opened = -1,
            empty = 0,
            oneBomb = 1,
            twoBomb = 2,
            threeBomb = 3,
            fourBomb = 4,
            fiveBomb = 5,
            sixBomb = 6,
            sevenBomb = 7,
            eightBomb = 8,
            bomb = 9
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Height = Height * 30 + Height;
            pictureBox1.Width = Width * 30 + Width;

            pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(pictureBox1.Image);

            textBox1.Visible = false;
            button1.Visible = false;

            NewGame();
        }
        private void NewGame()
        {
            for(int row = 0; row <= Width + 1; row++)
            {
                for (int col = 0; col <= Height + 1; col++)
                {
                    field[row, col] = Values.empty;
                }
            }
            Random random = new Random();

            int bombRow, bombCol;
            int unusedBombs = NumofBombs;

            while(unusedBombs > 0)
            {
                bombCol = random.Next(Height) + 1;
                bombRow = random.Next(Width) + 1;

                if (field[bombRow, bombCol] == Values.bomb)
                    continue;
                for (int row = bombRow - 1; row <=bombRow + 1; row++)
                {
                    for(int col = bombCol - 1; col <= bombCol + 1; col++)
                    {
                        if (field[row, col] != Values.bomb) field[row, col]++;
                    }
                }
                field[bombRow, bombCol] = Values.bomb;
                unusedBombs--;
            }
            DrawField();
        }
        private void DrawField()
        {
            for (int row = 1; row <= Width; row++)
            {
                for (int col = 1; col <= Height; col++)
                {
                    var x = (col - 1) * 30 + 1;
                    var y = (row - 1) * 30 + 1;
                    g.DrawImage(Properties.Resources.closed, new Point(x, y));
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var col = (Cursor.Position.X - this.Location.X) / 30;
            var row = (Cursor.Position.Y - this.Location.Y) / 30;
            if (row > 0 && row <= Width && col >= Height)
            {
                DrawFlag(row, col);

            }
            this.Refresh();
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            var col = (Cursor.Position.X - this.Location.X) / 30;
            var row = (Cursor.Position.Y - this.Location.Y) / 30;
            if (row > 0 && row <= Width && col >= Height)
            {
                OpenCell(row, col);
            }
            this.Refresh();
        }
        private void DrawFlag(int row, int col)
        {
            var x = (col - 1) * 30 + 1;
            var y = (row - 1) * 30 + 1;
            if (field[row, col] == Values.opened)
            {
                return;
            }
            g.DrawImage(Properties.Resources.flag, new Point(x, y));
        }
        private void OpenCell(int row, int col)
        {
            if (field[row, col] == Values.opened || row == 0 || row == Height + 1 || col == 0 || col == Width + 1)
            {
                return;
            }
            if (field[row, col] == Values.bomb)
            {
                DrawBomb(row, col);
                button1.Visible = true;
                textBox1.Visible = true;
                textBox1.Text = "вы проиграли :(";
                pictureBox1.Enabled = false;
            }
            else if (field[row, col] == Values.empty)
            {
                field[row, col] = Values.opened;
                DrawEmpty[row, col];
                OpenCell[row - 1, col - 1];
                OpenCell[row - 1, col];
                OpenCell[row - 1, col + 1];

                OpenCell[row, col - 1];
                OpenCell[row, col];
                
                OpenCell[row + 1, col - 1];
                OpenCell[row + 1, col];
                OpenCell[row + 1, col + 1];
            }
            else
            {
                DrawNumCell(row, col);
                field[row, col = Values.opened];
            }
            opened++
        }
    }
}
