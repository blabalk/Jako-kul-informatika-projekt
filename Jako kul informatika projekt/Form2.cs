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
            
            string slika = openFileDialog1.FileName;
            
            string spol = "";
            string kastriran = "";
            if (checkBox2.Checked == true)
            {
                kastriran = "kastriran";
            }
            else
            {
                kastriran = "nekastriran";
            }
            string cijepljen = "";
            if (checkBox1.Checked == true)
            {
                cijepljen = "cijepljen";
            }
            else
            {
                cijepljen = "necijepljen";
            }
            if (radioButton1.Checked == true)
            {
                spol = "musko";
            }
            else
            {
                spol = "zensko";
            }
            string s = textBox1.Text + "|" + textBox2.Text + "|" + textBox3.Text + "|" + spol + "|" + numericUpDown1.Text + "|" + dateTimePicker1.Text + "|" + cijepljen + "|" + kastriran + "|" + textBox4.Text + "|" + slika;
            Admin.SaveBook(s);
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            numericUpDown1.Value = 0;
            dateTimePicker1.Value = DateTime.Now;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            textBox4.Clear();
            pictureBox1.Image = null;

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
            openFileDialog1.ShowDialog();
            string slika = openFileDialog1.FileName;
            pictureBox1.Load(slika);
        }

        private PictureBox GetPictureBox1()
        {
            return pictureBox1;
        }

     

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string slika = openFileDialog1.FileName;
            pictureBox1.Load(slika);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
