using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringMethodEx
{
    internal class StringMethodSample
    {
        public void Sample()
        {
            string a = "Good Morning";
            string b = "Hello friend";
            string c = (string)a.Clone(); // Explicit cast to string to avoid CS8600
            Console.WriteLine(c);

            Console.WriteLine(a.CompareTo(b));
            Console.WriteLine(a.Equals(b));

            Console.WriteLine(a.StartsWith("G"));
            Console.WriteLine(a.StartsWith("S"));

            Console.WriteLine(b.EndsWith("d"));

            Console.WriteLine(a.Contains("b"));

            Console.WriteLine(a.GetType());

            Console.WriteLine(a.IndexOf("o"));

            Console.WriteLine(a.ToUpper());
            Console.WriteLine(b.ToLower());

            Console.WriteLine(a.Trim());

            Console.WriteLine(a.Insert(0,"hai"));

            Console.WriteLine(a.LastIndexOf("0"));

            Console.WriteLine(a.Remove(6));

            Console.WriteLine(b.Replace('d','D'));
            Console.WriteLine(b.Substring(2,5));
            char[] Ar = new char[20];
            a.CopyTo(0, Ar, 0, 5);
            for(int i = 0; i < Ar.Length; i++)
            {
                Console.WriteLine(Ar[i]);
            }
            
        }
    }
}
