using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat_Balázs_Dávid_12._07
{
    internal class FelderitoHomokfuto : TuleloJarmu
    {
        int nitroPalackok;
        public bool TurboAktiv { get; private set; }
        public int NitroPalackok
        {
            get => nitroPalackok;
            set => nitroPalackok = value < 1 || value > 10 ? throw new Exception("A nitró palackok száma csak 1 és 10 közötti egész szám lehet!") : value;
        }

        public FelderitoHomokfuto(string rendszam, int alapsebesseg, string uzemanyagTipus, int epitesiEv, string becenev, int nitroPalackok) : base(rendszam, alapsebesseg, uzemanyagTipus, epitesiEv, becenev)
        {
            NitroPalackok = nitroPalackok;
            TurboAktiv = false;
        }

        public FelderitoHomokfuto(string rendszam, string uzemanyagTipus, int epitesiEv, string becenev, int nitroPalackok) : base(rendszam,  100,uzemanyagTipus, epitesiEv, becenev)
        {
            NitroPalackok = nitroPalackok;
            TurboAktiv = false;
        }

        public FelderitoHomokfuto(string rendszam, string uzemanyagTipus, string becenev, int nitroPalackok) : base(rendszam, uzemanyagTipus, DateTime.Now.Year, becenev)
        {
            Alapsebesseg = 130;
            NitroPalackok = nitroPalackok;
            TurboAktiv = false;
        }

        public override int SzamitottSebesseg()
        {
            if (ElhasznaltE())
            {
                return Convert.ToInt32(Math.Round(Convert.ToDouble(Alapsebesseg) - Convert.ToDouble(Alapsebesseg) * 0.1, 0));
            }
            else if (!ElhasznaltE() && NitroPalackok>=4)
            {
                return Convert.ToInt32(Math.Round(Convert.ToDouble(Alapsebesseg) + Convert.ToDouble(Alapsebesseg) * 0.2, 0));
            }
            return Alapsebesseg;
        }

        public override void PortyaInditasa()
        {
            TurboAktiv = true;
            PortyaTeljesitese();
            Console.WriteLine($"A {Rendszam} rendszámú felderítő homokfutó: nitró befecskendezés élesítve, turbó bekapcsolva, irány a pusztaság!");
        }

        public override string ToString()
        {
            return base.ToString() + $"\n\rTípus: Felderítő homokfutó\n\rNitró palackok: {NitroPalackok} db\n\rTurbó mód: {(TurboAktiv?"Bekapcsolva":"Kikapcsolva")}\n\r******************************";
        }
    }
}
