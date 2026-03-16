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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string zapis = textBox1.Text + "C" + textBox2.Text + ";" + textBox3.Text + ";" + textBox4.Text + ";" + numericUpDown1.Value.ToString() + ";" + dateTimePicker1.Text + ";" + checkBox1.Text + ";" + checkBox2.Text;
            Admin.SaveBook(zapis);
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
               numericUpDown1.Value = 0;
               dateTimePicker1.Text = "";
            checkBox1.Checked = false;
            checkBox2.Checked = false;

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private PictureBox GetPictureBox1()
        {
            return pictureBox1;
        }

        private void button2_Click(object sender, EventArgs e, PictureBox pictureBox1)
        {
            openFileDialog1.ShowDialog();
            string slika = openFileDialog1.FileName;
            pictureBox1.Load(slika);
        }
    }
}
