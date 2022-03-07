namespace Claims.Common
{
    using System.Net.Mail;

    internal interface IApiProvider
    {
        void SendEmailWithAPIProvider(MailMessage objMailMessage, string sApiURL, string sApiDomain, string sApiKey);
    }
}
