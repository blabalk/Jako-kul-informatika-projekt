using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jako_kul_informatika_projekt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowDialog();
            Form5 form5 = new Form5();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowDialog();
            Form3 form3 = new Form3();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowDialog();
            Form6 form6 = new Form6();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowDialog();
            Form2 form2 = new Form2();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowDialog();
            Form4 form4 = new Form4();
        }
    }
}
