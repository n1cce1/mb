using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mobil forgalomban = new Mobil("705608425",DateTime.Now,"6235",86,3825,2.40);
            Mobil uj = new Mobil("703254412");

            Console.WriteLine(forgalomban.ToString());
            Console.WriteLine(uj.ToString());

            KodCsere kodcsere = new KodCsere(forgalomban);

            Console.WriteLine(kodcsere.regiEllenoriz());

            Console.ReadKey();
        }
    }
}
