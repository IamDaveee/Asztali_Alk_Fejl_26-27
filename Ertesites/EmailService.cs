
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Threading.Tasks;

namespace Ertesites
{
    public class EmailService
    {
        private readonly string smtpServer;
        private readonly int smtpPort;
        private readonly string senderEmail;
        private readonly string senderName;
        private readonly string username;
        private readonly string password;

        public EmailService(
            string smtpServer,
            int smtpPort,
            string senderEmail,
            string senderName,
            string username,
            string password)
        {
            this.smtpServer = smtpServer;
            this.smtpPort = smtpPort;
            this.senderEmail = senderEmail;
            this.senderName = senderName;
            this.username = username;
            this.password = password;
        }

        public async Task EmailKuldesAsync(
            string cimzettEmail,
            string cimzettNev,
            string targy,
            string uzenet)
        {
            var email = new MimeMessage();

            email.From.Add(
                new MailboxAddress(senderName, senderEmail));

            email.To.Add(
                new MailboxAddress(cimzettNev, cimzettEmail));

            email.Subject = targy;

            email.Body = new TextPart("plain")
            {
                Text = uzenet
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(
                    smtpServer,
                    smtpPort,
                    SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(username, password);

                await client.SendAsync(email);

                await client.DisconnectAsync(true);
            }
        }
    }
}
