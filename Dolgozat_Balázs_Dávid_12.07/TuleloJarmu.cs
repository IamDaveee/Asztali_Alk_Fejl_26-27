using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat_Balázs_Dávid_12._07
{
    abstract class TuleloJarmu
    {
        string rendszam;
        int alapsebesseg;
        string uzemanyagTipus;
        int epitesiEv;
        public string Becenev { get; set; }

        public int PortyakSzama { get; private set; }

        public string Rendszam
        {
            get => rendszam;
        }

        public int Alapsebesseg
        {
            get => alapsebesseg;
            set
            {
                if (value<=0)
                {
                    throw new Exception("Hiba! A sebességnek pozitív számnak kell lennie!");
                }
                else if (value<40 || value>250)
                {
                    throw new Exception("Az alapsebesség csak 40 és 250 km/h között lehet!");
                }
                alapsebesseg = value;
            }
        }

        public string UzemanyagTipus
        {
            get => uzemanyagTipus;
            set => uzemanyagTipus = value != "Benzin" && value != "Dízel" && value != "Elektromos" ? throw new Exception("A megadott üzemanyag érvénytelen! Csak Benzin, Dízel vagy Elektromos motor szerelhető be.") : value;
        }

        public int EpitesiEv
        {
            get => epitesiEv;
            private set => epitesiEv = value < 1970 || value > 2050 ? throw new Exception("„Az építési év csak 1970 és 2050 közötti érték lehet!") : value;
        }

        protected TuleloJarmu(string rendszam, int alapsebesseg, string uzemanyagTipus, int epitesiEv, string becenev)
        {
            this.rendszam = rendszam;
            Alapsebesseg = alapsebesseg;
            UzemanyagTipus = uzemanyagTipus;
            EpitesiEv = epitesiEv;
            PortyakSzama = 0;
            Becenev = becenev;
        }

        protected TuleloJarmu(string rendszam, string uzemanyagTipus, int epitesiEv, string becenev)
        {
            this.rendszam = rendszam;
            Alapsebesseg = 100;
            UzemanyagTipus = uzemanyagTipus;
            EpitesiEv = epitesiEv;
            PortyakSzama = 0;
            Becenev = becenev;
        }

        protected TuleloJarmu(string rendszam, string uzemanyagTipus, string becenev)
        {
            this.rendszam = rendszam;
            Alapsebesseg = 110;
            UzemanyagTipus = uzemanyagTipus;
            EpitesiEv = DateTime.Now.Year;
            PortyakSzama = 0;
            Becenev = becenev;
        }

        public void PortyaTeljesitese()
        {
            PortyakSzama = PortyakSzama+1;
        }

        public bool ElhasznaltE()
        {
            if ((DateTime.Now.Year - EpitesiEv) > 15)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public abstract int SzamitottSebesseg();

        public abstract void PortyaInditasa();

        public override string ToString()
        {
            return $"***************{Rendszam}***************\n\rBecenév: {Becenev}\n\rÉpítési év: {EpitesiEv} (Elhasznált: {(ElhasznaltE()?"Igen":"Nem")})\n\rÜzemanyag: {UzemanyagTipus}\n\rAlapsebbesség: {Alapsebesseg} km/h\n\rSzámított végsebesség: {SzamitottSebesseg()} km/h\n\rTeljesített portyák: {PortyakSzama} db";
        }
    }
}
