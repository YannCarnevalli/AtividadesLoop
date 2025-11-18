using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadesLoop
{
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void ex1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ex1While ex1while = new Ex1While();
            this.Hide();
            ex1while.Show();
        }

        private void ex1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Ex1DoWhile ex1DoWhile = new Ex1DoWhile();
            this.Hide();
            ex1DoWhile.Show();
        }

        private void ex1ToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Ex1for ex1For = new Ex1for();
            this.Hide();
            ex1For.Show();
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ex2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ex2While ex2while = new Ex2While();
            this.Hide();
            ex2while.Show();
        }

        private void ex2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Ex2DoWhile ex2dowhile = new Ex2DoWhile();
            this.Hide();
            ex2dowhile.Show();
        }

        private void ex2ToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Ex2For ex2for = new Ex2For();
            this.Hide();
            ex2for.Show();
        }

        private void ex3ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exercicio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ex3 ex3while = new Ex3();
            this.Hide();
            ex3while.Show();
        }
    }
}
