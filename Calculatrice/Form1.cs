using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculatrice
{
    public partial class JK_Calculator : Form
    {
        public JK_Calculator()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_zero_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void textBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button_virgule_Click(object sender, EventArgs e)
        {
            textBox1.Text += ",";
        }

        private void button_plus_Click(object sender, EventArgs e)
        {
            textBox1.Text += "+";
        }

        private void button_moins_Click(object sender, EventArgs e)
        {
            textBox1.Text += "-";
        }

        private void button_multiplier_Click(object sender, EventArgs e)
        {
            textBox1.Text += "*";
        }

        private void button_diviser_Click(object sender, EventArgs e)
        {
            textBox1.Text += "/";
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        protected void calculer()
        {
            string donnees = textBox1.Text;
            try
            {
                DataTable table = new DataTable();
                var resultat = table.Compute(donnees, null);
                textBox1.Text += Environment.NewLine + "=" + Environment.NewLine + resultat;
            }
            catch (Exception)
            {
                textBox1.Text += Environment.NewLine + "=" + Environment.NewLine + "erreur dans l'evaluationdes données corrige ta saisie";
            }
        }

       protected void button_egal_Click(object sender, EventArgs e)
        {
            calculer();
        }
        
        private void button_diviser_MouseHover(object sender, EventArgs e)
        {
            //BackColor("blue");
        }
    }
}