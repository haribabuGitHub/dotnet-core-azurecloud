using System;
namespace Claims.Common
{
    internal static class ApiProviderFactory
    {
        public static IApiProvider CreateAPIProviderFactory(ApiProviderTypeEnumeration.ApiProviderType APIProviderType)
        {
            IApiProvider objIAPIProvider = null;
            switch (APIProviderType)
            {
                case ApiProviderTypeEnumeration.ApiProviderType.Mailgun:
                    objIAPIProvider = new MailgunApiProvider();
                    break;
                case ApiProviderTypeEnumeration.ApiProviderType.Sendgrid:
                    objIAPIProvider = new SendgridApiProvider();
                    break;
                default:
                    break;
            }

            return objIAPIProvider;
        }
    }

    internal class ApiProviderTypeEnumeration
    {
        /// <summary>
        /// Enumeration for APIProvider Type. It will be used to Instantiate appropriate Class.
        /// </summary>
        public enum ApiProviderType
        {
            Mailgun = 1,
            Sendgrid = 2,
        }
    }

    public static class ApiProviderCommonFunctions
    {
        internal static ApiProviderTypeEnumeration.ApiProviderType APIProviderType(string sAPIProvider)
        {
            ApiProviderTypeEnumeration.ApiProviderType enumAPIProviderType;
            enumAPIProviderType = (ApiProviderTypeEnumeration.ApiProviderType)Enum.Parse(typeof(ApiProviderTypeEnumeration.ApiProviderType), sAPIProvider);
            return enumAPIProviderType;
        }
    }
}