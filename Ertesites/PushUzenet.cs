using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ertesites
{
    internal class PushUzenet:Ertesites
    {
        string cimzett;
        DateTime kuldes;
        public override string Cimzett
        {
            get => cimzett;
            set
            {
                string[] cimzettTomb = value.Split('.');
                if (cimzettTomb.Length != 4)
                {
                    throw new Exception("Hiba! Nem valós IP cím.");
                }
                cimzett = value;
            }
        }

        public override DateTime KuldesIdeje
        {
            get => kuldes;
        }

        public PushUzenet(string cimzett, string uzenetSzoveg) : base(cimzett, uzenetSzoveg)
        {
        }

        public override string UzenetElokeszitese()
        {
            return base.UzenetElokeszitese();
        }

        public override async Task Kuldes()
        {
            kuldes = DateTime.Now;
            Console.WriteLine($"Az üzenet elküldve!\n\tCímzett: {Cimzett}\n\tSzöveg: {UzenetSzoveg}\n\tKüldés Ideje: {KuldesIdeje}");
        }
    }
}
