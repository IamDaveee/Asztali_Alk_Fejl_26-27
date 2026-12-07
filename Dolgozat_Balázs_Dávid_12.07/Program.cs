using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat_Balázs_Dávid_12._07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                List<TuleloJarmu> jarmuvek = new List<TuleloJarmu>
                {
                    new FelderitoHomokfuto("MAD-01", 120, "Dízel", 2024, "Vaskéz", 5),
                    new FelderitoHomokfuto("RST-04", "Benzin", 2005, "Rozsdás", 6),
                    new FelderitoHomokfuto("SLN-09", "Elektromos", "Tesla", 2),
                    new PancelozottSzallito("WAR-99", 90, "Dízel", 2019, "Monolit", 1500),
                    new PancelozottSzallito("TIT-50", "Dízel", "Behemót", 4500),
                    new PancelozottSzallito("CRG-12", "Benzin", 2001,"Isti", 1800),
                };

                PancelozottSzallito p=(PancelozottSzallito)jarmuvek[3];
                p.Rakodas(1000);

                foreach (var item in jarmuvek)
                {
                    item.PortyaInditasa();
                    Console.WriteLine(item.ToString());
                    Console.WriteLine();
                }

                int szamlalo = 0;

                foreach (var item in jarmuvek)
                {
                    if (item.ElhasznaltE()==true)
                    {
                        szamlalo++;
                    }
                }

                int szamitottveg = 0;
                int index = 0;
                int aktualis = 0;
                foreach (var item in jarmuvek)
                {
                    if (item.SzamitottSebesseg()>szamitottveg)
                    {
                        szamitottveg = item.SzamitottSebesseg();
                        index = aktualis;
                    }
                    aktualis++;
                }
                Console.WriteLine($"Elhasznált járművek száma: {szamlalo}\nLegnagyobbvégsebesség: {jarmuvek[index].Rendszam} - {jarmuvek[index].SzamitottSebesseg()} km/h");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            
        }
    }
}
