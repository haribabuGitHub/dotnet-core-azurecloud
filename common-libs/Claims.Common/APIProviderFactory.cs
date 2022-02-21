using System;
namespace Claims.Common
{
    internal class APIProviderFactory
    {
        public static IAPIProvider CreateAPIProviderFactory(APIProviderTypeEnumeration.eAPIProviderType APIProviderType)
        {
            IAPIProvider objIAPIProvider = null;
            try
            {
                switch (APIProviderType)
                {
                    case APIProviderTypeEnumeration.eAPIProviderType.Mailgun:
                        objIAPIProvider = new MailgunAPIProvider();
                        break;
                    case APIProviderTypeEnumeration.eAPIProviderType.Sendgrid:
                        objIAPIProvider = new SendgridAPIProvider();
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return objIAPIProvider;
        }
    }

    internal class APIProviderTypeEnumeration
    {
        /// <summary>
        /// Enumeration for APIProvider Type. It will be used to Instantiate appropriate Class.
        /// </summary>
        public enum eAPIProviderType
        {
            Mailgun = 1,
            Sendgrid = 2,
        }
    }

    public class APIProviderCommonFunctions
    {
        internal static APIProviderTypeEnumeration.eAPIProviderType APIProviderType(string sAPIProvider)
        {
            APIProviderTypeEnumeration.eAPIProviderType enumAPIProviderType;
            try
            {
                enumAPIProviderType = (APIProviderTypeEnumeration.eAPIProviderType)Enum.Parse(typeof(APIProviderTypeEnumeration.eAPIProviderType), sAPIProvider);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return enumAPIProviderType;
        }
    }
}
