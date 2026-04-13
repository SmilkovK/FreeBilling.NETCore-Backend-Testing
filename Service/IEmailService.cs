namespace FreeBilling_PluralSight._10_.Service
{
    public interface IEmailService
    {
        void SendEmail(string to,string from, string subject, string body);
    }
}
