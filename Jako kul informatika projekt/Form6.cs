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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private void Form6_Load(object sender, EventArgs e)
        {
            List<string> lista = Admin.Pretrazi();
            int brojac = 0;
            foreach (string s in lista)
            {
                brojac++;
            }
            listBox1.Items.Add("Broj zivotinja u azilu: " + brojac);
            List<string> udomitelj = Admin.UcitajUdomitelje();
            int udomljenih = 0;
            foreach (string s in udomitelj)
            {
                udomljenih++;
            }
            listBox1.Items.Add("Broj udomljenih zivotinja: " + udomljenih);
            listBox1.Items.Add("Broj zivotinja koje su još uvijek u azilu: " + (brojac - udomljenih));
            listBox1.Items.Add("Prosječna dob zivotinja u azilu: " + Admin.ProsjecnaDob() + " godina");


        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
