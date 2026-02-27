using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp18
{
    internal class Auto
    {
        public Auto(int kolcsonzesSzama, string ugyfel, string rendszam, string automarka, string automodell, decimal napiDij, DateTime mettol, DateTime meddig)
        {
            KolcsonzesSzama = kolcsonzesSzama;
            Ugyfel = ugyfel;
            Rendszam = rendszam;
            Automarka = automarka;
            Automodell = automodell;
            NapiDij = napiDij;
            Mettol = mettol;
            Meddig = meddig;
        }

        public int KolcsonzesSzama { get; set; }
        public string Ugyfel { get; set; }
        public string Rendszam { get; set; }
        public string Automarka { get; set; }
        public string Automodell { get; set; }
        public decimal NapiDij { get; set; }
        public DateTime Mettol { get; set; }
        public DateTime Meddig { get; set; }

        public decimal TeljesDij()
        {
            return (Meddig - Mettol).Days * NapiDij;
        }
    }
}
