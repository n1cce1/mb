using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobil
{
    internal class KodCsere
    {
        public string regikod;
        public string ujkod;

        private Mobil Mobil;

        public KodCsere(Mobil mobil)
        {
            this.Mobil = mobil;
        }

        public bool regiEllenoriz()
        {
            Console.WriteLine("Adja meg a regi pin kodjat: ");
            string ellenoriz = Console.ReadLine();
            if(ellenoriz == Mobil.pin_kod)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Hibás PIN kód!");
                return false;
            }
        }

        //public void beker(string out K1; string)
    }
}
