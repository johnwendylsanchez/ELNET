using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winOOPReview
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void classToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void squareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 rbtnSquare = new Form1();
            rbtnSquare.Show();
        }

        private void circleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 rbtnCircle = new Form1();
            rbtnCircle.Show();
        }

        private void rectangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 rbtnRectangle = new Form1();
            rbtnRectangle.Show();
        }
    }
}
