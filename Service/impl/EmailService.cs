namespace FreeBilling_PluralSight._10_.Service.impl
{
    public class EmailService(ILogger<EmailService> logger) : IEmailService
    {
        private readonly ILogger<EmailService> logger = logger;

        public void SendEmail(string to, string from, string subject, string body)
        {
            logger.LogInformation("Sending email to {To} from {From} with subject {Subject} and body {Body}", to, from, subject, body);
        }
    }
}
