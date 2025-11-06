using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobil
{
    internal class Mobil
    {
        public DateTime SIM_ErvenyessegiIdo;
        public string pin_kod;
        public string telefonszam;
        public double toltottseg;
        public double egyenleg;
        public double adatmennyiseg;
        int limit_osszeg;
        int percdij;
        int sms_dij;
        int osszesperc;

        public Mobil(string telefonszam,DateTime SIM_ErvenyessegiIdo, string pin_kod, double toltottseg, double egyenleg, double adatmennyiseg)
        {
            this.telefonszam = telefonszam;
            this.SIM_ErvenyessegiIdo = SIM_ErvenyessegiIdo;
            this.pin_kod = pin_kod;
            this.toltottseg = toltottseg;
            this.egyenleg = egyenleg;
            this.adatmennyiseg = adatmennyiseg;
            
        }

        public Mobil(string telefonszam)
        {
            this.telefonszam = telefonszam;
            SIM_ErvenyessegiIdo = DateTime.Now.AddMonths(6);
            pin_kod = "1234";
            toltottseg = 50;
            egyenleg = 500;
            adatmennyiseg = 0.20;
        }

        public override string ToString()
        {
            return $"\n\tTelefonszám: {telefonszam}\n\tSim kartya ervenyessegi ido: {SIM_ErvenyessegiIdo:yyyy-MM-dd}\n\tPin kod: {pin_kod}\n\tToltottseg: {toltottseg}%\n\tEgyenleg: {egyenleg:c0}\n\tAdatmennyiseg: {adatmennyiseg:f2}\n\t";
        }

        public void pinkodcsere()
        {

        }
    }
}
