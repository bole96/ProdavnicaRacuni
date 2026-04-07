using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp16
{
    public class Racun
    {
        private string sifra;
        private double vrednost;
        private int brojRata;
        private double iznos;

        public string Sifra { get => sifra; set => sifra = value; }
        public double Vrednost { get => vrednost; set => vrednost = value; }
        public int BrojRata { get => brojRata; set => brojRata = value; }
        public double Iznos { get => iznos; set => iznos = value; }

        public override string ToString()
        {
            return $"\n\rSifra: {sifra} | Ukupna vrednost: {vrednost} | Broj rata: {brojRata} | Iznos: {iznos}";
        }

    }
}
