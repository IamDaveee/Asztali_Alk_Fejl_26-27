
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ertesites
{
    internal class EmailErtesites : Ertesites
    {
        private string cimzett;
        private DateTime kuldes;

        public override string Cimzett
        {
            get => cimzett;
            set => cimzett = value.Contains('@')
                ? value
                : throw new Exception(
                    "A címzettnek tartalmaznia kell a @ karaktert!");
        }

        public override DateTime KuldesIdeje
        {
            get => kuldes;
        }

        public EmailErtesites(
            string cimzett,
            string uzenetSzoveg)
            : base(cimzett, uzenetSzoveg)
        {
        }

        public override string UzenetElokeszitese()
        {
            return base.UzenetElokeszitese();
        }

        public override async Task Kuldes()
        {
            // Gmail App Password
            string appPassword = "qasggbysiwtudqtv";

            if (string.IsNullOrWhiteSpace(appPassword))
            {
                throw new Exception(
                    "Nincs megadva a Gmail App Password!"
                );
            }

            var emailService = new EmailService(
                "smtp.gmail.com",
                587,
                "twixecske@gmail.com",
                "Értesítés",
                "twixecske@gmail.com",
                appPassword
            );

            await emailService.EmailKuldesAsync(
                Cimzett,
                "Felhasználó",
                "Érkező üzenet",
                UzenetSzoveg
            );

            kuldes = DateTime.Now;

            Console.WriteLine(
                $"Az üzenet elküldve!\n" +
                $"\tCímzett: {Cimzett}\n" +
                $"\tSzöveg: {UzenetSzoveg}\n" +
                $"\tKüldés ideje: {KuldesIdeje}"
            );
        }
    }
}