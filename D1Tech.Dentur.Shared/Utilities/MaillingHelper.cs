using D1Tech.Dentur.Shared.Configurations;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace D1Tech.Dentur.Service.Utilities
{
    public class MaillingHelper
    {
        private static MaillingHelper? _instance;
        private static IConfiguration? _configuration;

        private MaillingHelper()
        {
            _configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .Build();
        }

        public static MaillingHelper Instance()
        {
            _instance ??= new();
            return _instance;
        }

        public void SendMail(string email, string subject, string body)
        {
            MailConfiguration mailConfiguration = _configuration!.GetSection("MailSettings").Get<MailConfiguration>()!;

            MimeMessage message = new();
            message.From.Add(new MailboxAddress(mailConfiguration.SenderName, mailConfiguration.UserName));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using SmtpClient smtpClient = new();
            smtpClient.Connect(mailConfiguration.SmtpServer, mailConfiguration.SmtpPort, SecureSocketOptions.Auto);
            smtpClient.Authenticate(mailConfiguration.UserName, mailConfiguration.Password);

            smtpClient.Send(message);
        }
    }
}
