using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jako_kul_informatika_projekt
{
    internal class Admin
    {
            public static void SaveBook(string s)
            {
                StreamWriter sw = new StreamWriter("books.txt", true);
                sw.WriteLine(s);
                sw.Close();
            }
        public static List<string> Pretrazi()
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("books.txt");
            string linija = sr.ReadLine();
            while (linija !=null)
            {
                books.Add(linija);
                linija = sr.ReadLine();
            }
            sr.Close();
            return books;
        }
        public static List<string> Vrste()
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("azil.txt");
            string linija = sr.ReadLine();
            while (linija != null)
            {
                string[] dijelovi = linija.Split('|');
                string vrsta = dijelovi[1];
                books.Add(vrsta);
                linija = sr.ReadLine();
            }
            sr.Close();
            return books;
        }

        public static List<string> PronadiPoVrsti(string kriterij)
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("azil.txt");
            string linija = sr.ReadLine();
            while (linija != null)
            {
                string[] dijelovi = linija.Split('|');
                if (dijelovi[1] == kriterij)
                {
                    books.Add(linija);
                }
                linija = sr.ReadLine();
            }
            sr.Close();
            return books;


        }
        public static void UnosUdomitelja(string s)
        {
            StreamWriter sw = new StreamWriter("udomitelji.txt", true);
            sw.WriteLine(s);
            sw.Close();


        }

        public static List<string> UcitajUdomitelje()
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("udomitelji.txt");
            string linija = sr.ReadLine();
            while (linija != null)
            {
                books.Add(linija);
                linija = sr.ReadLine();
            }
            sr.Close();
            return books;
        }

        public static double ProsjecnaDob()
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("azil.txt");
            string linija = sr.ReadLine();
            int brojac = 0;
            int suma = 0;
            while (linija != null)
            {
                string[] dijelovi = linija.Split('|');
                int dob = int.Parse(dijelovi[4]);
                suma += dob;
                brojac++;
                linija = sr.ReadLine();
            }
            sr.Close();
            double prosjek = (double)suma / brojac;
            return prosjek;

        }

    }
}
