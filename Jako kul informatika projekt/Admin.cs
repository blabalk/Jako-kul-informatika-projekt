using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public static List<string> Pretrazi(string zapis)
        {
            List<string> books = new List<string>();
            StreamReader sr = new StreamReader("books.txt");
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                if (line.Contains(zapis))
                {
                    books.Add(line);
                }
            }
            sr.Close();
            return books;
        }

    }
}
