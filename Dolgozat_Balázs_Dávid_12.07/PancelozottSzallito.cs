using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat_Balázs_Dávid_12._07
{
    internal class PancelozottSzallito : TuleloJarmu
    {
        int rakterKapacitas;
        public int AktualisRakomany { get; private set; }
        public int RakterKapacitas
        {
            get => rakterKapacitas;
            set => rakterKapacitas = value < 500 || value > 10000 ? throw new Exception("A raktér kapacitása csak 500 és 10 000 kg között lehet!") : value;
        }

        public PancelozottSzallito(string rendszam, int alapsebesseg, string uzemanyagTipus, int epitesiEv, string becenev, int rakterKapacitas) : base(rendszam, alapsebesseg, uzemanyagTipus, epitesiEv, becenev)
        {
            RakterKapacitas = rakterKapacitas;
            AktualisRakomany = 0;
        }

        public PancelozottSzallito(string rendszam, string uzemanyagTipus, string becenev, int rakterKapacitas) : base(rendszam, 85, uzemanyagTipus, DateTime.Now.Year, becenev)
        {
            RakterKapacitas = rakterKapacitas;
            AktualisRakomany = 0;
        }

        public PancelozottSzallito(string rendszam, string uzemanyagTipus, int epitesiEv, string becenev, int rakterKapacitas) : base(rendszam, 100, uzemanyagTipus, epitesiEv, becenev)
        {
            RakterKapacitas = rakterKapacitas;
            AktualisRakomany = 0;
        }

        public void Rakodas(int mennyiseg)
        {
            if (mennyiseg<1)
            {
                throw new Exception("„A rakodott mennyiségnek pozitívnak kell lennie!");
            }
            if (mennyiseg+AktualisRakomany>RakterKapacitas)
            {
                throw new Exception("Túlterhelés! A futómű nem bír el ennyi ellátmányt!");
            }
            AktualisRakomany = AktualisRakomany + mennyiseg;
        }

        public override int SzamitottSebesseg()
        {
            if (RakterKapacitas>2000)
            {
                return Convert.ToInt32(Math.Round(Convert.ToDouble(Alapsebesseg) - Convert.ToDouble(Alapsebesseg) * 0.15, 0));
            }
            if (ElhasznaltE())
            {
                return Convert.ToInt32(Math.Round(Convert.ToDouble(Alapsebesseg) - Convert.ToDouble(Alapsebesseg) * 0.1, 0));
            }
            return Alapsebesseg;
        }

        public override void PortyaInditasa()
        {
            PortyaTeljesitese();
            Console.WriteLine($"Páncélozott szállító ({Rendszam}): ajtók lezárása ({AktualisRakomany} kg ellátmány), indulás a bázisra!");
            AktualisRakomany = 0;
        }

        public override string ToString()
        {
            return base.ToString() + $"\n\rTípus: Páncélozott szállító\n\rKapacitás: {RakterKapacitas} kg (Aktuális rakomány: {AktualisRakomany} kg)\n---------------";
        }
    }
}
