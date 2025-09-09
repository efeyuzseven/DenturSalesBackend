namespace D1Tech.Dentur.Shared.Configurations
{
    public class MailConfiguration
    {
        public string SmtpServer { get; private set; }

        public int SmtpPort { get; private set; }

        public string SenderName { get; private set; }

        public string UserName { get; private set; }

        public string Password { get; private set; }

        public MailConfiguration(string smtpServer, int smtpPort, string senderName, string userName, string password)
        {
            SmtpServer = smtpServer;
            SmtpPort = smtpPort;
            SenderName = senderName;
            UserName = userName;
            Password = password;
        }
    }
}
