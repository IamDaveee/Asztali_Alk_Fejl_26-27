using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ertesites
{
    abstract class Ertesites
    {
        public string UzenetSzoveg { get; set; }
        public abstract string Cimzett { get; set; }
        public abstract DateTime KuldesIdeje { get; }

        protected Ertesites(string cimzett, string uzenetSzoveg)
        {
            Cimzett = cimzett;
            UzenetSzoveg = uzenetSzoveg;
        }

        public abstract Task Kuldes();

        public virtual string UzenetElokeszitese()
        {
            return $"Az üzenet küldésre kész.\n\tCímzett: {Cimzett}\n\tSzöveg: {UzenetSzoveg}\n\tTípus: {GetType().Name}";
        }
    }
}
