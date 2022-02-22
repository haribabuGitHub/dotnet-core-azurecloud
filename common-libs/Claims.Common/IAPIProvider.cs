namespace Claims.Common
{
    using System.Net.Mail;

    internal interface IAPIProvider
    {
        void SendEmailWithAPIProvider(MailMessage objMailMessage, string sApiURL, string sApiDomain, string sApiKey);
    }
}
