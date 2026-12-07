using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ertesites
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                EmailErtesites e1 = new EmailErtesites(
                    "furesz.istvan06@gmail.com",
                    "alma"
                );

                Console.WriteLine(e1.UzenetElokeszitese());

                await e1.Kuldes();

                Console.WriteLine();

                SmsErtesites s1 = new SmsErtesites(
                    "+36",
                    "korte"
                );

                Console.WriteLine(s1.UzenetElokeszitese());

                await s1.Kuldes();

                Console.WriteLine();

                PushUzenet p1 = new PushUzenet(
                    "192.168.0.3",
                    "Barack"
                );

                Console.WriteLine(p1.UzenetElokeszitese());

                await p1.Kuldes();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt:");
                Console.WriteLine(ex.ToString());
            }
        }
    }
}