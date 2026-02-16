using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZahlenRathenWPF
{
    class Functions
    {
        public HashSet<int> zahlenRathen()
        {
            HashSet<int> randZahl = new HashSet<int>();
            Random random = new Random();
            while (randZahl.Count < 3)
            {
                int randomNumber = random.Next(1, 10);
                randZahl.Add(randomNumber);
            }

            return randZahl;
        }

        public HashSet<int> zahleneingeben(int z1,int z2,int z3 )
        {
            HashSet<int> eingabe = new HashSet<int>();
            eingabe.Add(z1);
            eingabe.Add(z2);
            eingabe.Add(z3);
            Debug.WriteLine("Eingabe Zahl: ");
            Debug.WriteLine(eingabe);
            return eingabe;
        }

        public string getzahlenRathen(HashSet<int> set)
        {
            StringBuilder sb = new StringBuilder();
            Debug.WriteLine("Zufällige Zahlen: ");
            foreach (int i in set)
            {
                Debug.Write(i);
                sb.Append(Convert.ToString(i));
            }
            
            return sb.ToString();
        }

        public string geteingabeZahlen(HashSet<int> set)
        {
            StringBuilder sb = new StringBuilder();
            Debug.WriteLine("Gegebene Zahlen: ");
            foreach (int i in set)
            {
                Debug.Write(i);
                sb.Append(Convert.ToString(i));

            }
            return sb.ToString();
        }

        public int zahlVergleicheninZahl(HashSet<int> set1, HashSet<int> set2)
        {
            HashSet<int> richtigeZahl = new HashSet<int>(set1);
            richtigeZahl.IntersectWith(set2);

            return richtigeZahl.Count;
        }

        public int zahlVergleicheninPos(HashSet<int> set1, HashSet<int> set2)
        {
            int count = 0;
            for (int i = 0; i < Math.Min(set1.Count, set2.Count); i++)
            {
                if (set1.ElementAt(i) == set2.ElementAt(i))
                    count++;

            }
            return count;
        }

    }
}
