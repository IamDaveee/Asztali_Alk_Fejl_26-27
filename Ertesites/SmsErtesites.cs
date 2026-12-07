using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ertesites
{
    internal class SmsErtesites:Ertesites
    {
        string cimzett;
        DateTime kuldes;
        public override string Cimzett
        {
            get => cimzett;
            set => cimzett = value.First() == '+' ? value : throw new Exception("Hiba! A címzettnek '+' karakterrel kell kezdődnie.");
        }
        public override DateTime KuldesIdeje
        {
            get => kuldes;
        }

        public SmsErtesites(string cimzett, string uzenetSzoveg) : base(cimzett, uzenetSzoveg)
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
