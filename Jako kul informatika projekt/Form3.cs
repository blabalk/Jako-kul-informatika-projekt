using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Jako_kul_informatika_projekt
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            // Assuming you want to display the result of Admin.Pretrazi or similar,
            // since Admin.SaveBook returns void and cannot be used in foreach.
            foreach (string sw in Admin.Pretrazi("books.txt"))
            {
                listBox1.Items.Add(sw);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            List<string> zivotinje = new List<string>();
            foreach (string linija in zivotinje)
            {
                listBox1.Items.Add(linija.Replace(";","")); 
            }
            string[] prvi = zivotinje[0].Split(';');
            
        }
    }
}
