using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Reflection;

namespace Claims.Common
{
    public class AcrosoftSection
    {
        #region Static Public Properties
        public static string AcrosoftAttachmentsTypeKey { get; set; }
        public static string AcrosoftUsersTypeKey { get; set; }
        public static string AcrosoftGeneralStorageTypeKey { get; set; }
        public static string AcrosoftPolicyTypeKey { get; set; }
        public static string EventFolderFriendlyName { get; set; }
        public static string ClaimFolderFriendlyName { get; set; }
        public static string UsersFolderFriendlyName { get; set; }
        public static string GeneralFolderFriendlyName { get; set; }
        public static string PolicyFolderFriendlyName { get; set; }
        public static string AcrosoftSkin { get; set; }
        public static string AsAnywhereLink { get; set; }
        public static string AuthService { get; set; }
        public static string ASObjectWebService { get; set; }
        public static string ASBaseWebService { get; set; }
        public static string IndexService { get; set; }
       
        public static string SearchFolderBeforeCreate { get; set; }

        public static string UseCommonAcrosoftUser { get; set; }
        public static string AcrosoftUsername { get; set; }
        public static string AcrosoftUserPassword { get; set; }
        
        public static UserMapSection AcroUserMapSection { get; set; }

        public static string AcrosoftSubFolderName { get; set; }

        public static string ShowMCMForFunds { get; set; }
        
        public static string UseRMADocumentManagementForEntity { get; set; }        

        private static string m_sConnString = string.Empty;
        private static int m_iClientId = 0;

        #endregion

        /// <summary>       
        /// Populates all of the Acrosoft Section 
        /// static properties through Reflection
        /// by reading the values from the database in MT-Environments for Cloud.
        /// </summary>
        public static void GetAcrosoftSection(string sConnString, int iClientId, IConfiguration jsonConfig)
        {
            NameValueCollection nvCollAcrosoft = RMConfigurationManager.GetSectionSettings("Acrosoft", sConnString, iClientId, jsonConfig);

            AcrosoftSection objAcrosoftSection = new AcrosoftSection();

            Type typAcrosoftSection = Type.GetType("Riskmaster.Common.AcrosoftSection");

            PropertyInfo[] objProps = typAcrosoftSection.GetProperties();

            foreach (PropertyInfo objProp in objProps)
            {
                objProp.SetValue(objAcrosoftSection, nvCollAcrosoft[objProp.Name], null);
            }

            if ((!string.IsNullOrEmpty(UseCommonAcrosoftUser)) && Convert.ToBoolean(UseCommonAcrosoftUser))
            {
                AcroUserMapSection = ConfigurationManager.GetSection("UserMapList") as UserMapSection;
            }

        }
    }
}
