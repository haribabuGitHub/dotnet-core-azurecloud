using Claims.Common;
using Claims.Db;
using Claims.Model;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claims.ResourceAPI.Helpers
{
    public class SqlHelper
    {
        /// <summary>
        /// Gets the resources for page based on PageId.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">The Page Name</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">AppSetting Keys</param>
        /// <param name="ConnectionStringKeys">Connnection StringKeys</param>
        /// <returns></returns>
        internal static Dictionary<string, string> GetResourcesForPage(ref int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            if (pageId > 0)
            {
                sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_ID = ~PAGEID~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                sqlParameters.Add("PAGEID", pageId);
                sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
            }
            else
            {
                sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_NAME = ~PAGENAME~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                sqlParameters.Add("PAGENAME", pageName);
                sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
            }

            return PopulateUserLanguageDictionary(ref pageId, userLanguageCode, sSQL, sqlParameters, clientId, configKeys, ConnectionStringKeys);
        }

        /// <summary>
        /// Gets Resource values based on the resource key provided
        /// </summary>
        /// <param name="objUserLogin">User Login instance</param>
        /// <param name="configKeys">Configuration keys</param>
        /// <param name="ConnectionStringKeys">Connection string keys</param>
        /// <param name="resourceKey">resource key to search</param>
        /// <param name="pageId">Page Id</param>
        /// <param name="pageName">Optional Page Name, used when Page Id is 0</param>
        /// <returns>Resource values for the corresponding resource key</returns>
        public static Dictionary<string, string> GetResourceValues(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys, string resourceKey, int pageId, string pageName = "")
        {
            StringBuilder sbSql = new StringBuilder();
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            Dictionary<string, string> resourceList = new Dictionary<string, string>();
            DbReader objReader = null;
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0];
            dictParam.Add("NativeLanguage", objUserLogin.objUser.NlsCode);            
            dictParam.Add("LanguageCode", sBaseLangCode);

            if (pageId > 0)
            {
                dictParam.Add("PageId", pageId);
                sbSql.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
                sbSql.AppendFormat(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_ID = LR2.PAGE_ID AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
                sbSql.AppendFormat(" AND LR2.LANGUAGE_ID=~NativeLanguage~ WHERE LR1.PAGE_ID = ~PageId~ AND LR1.LANGUAGE_ID=~LanguageCode~ AND LR1.RESOURCE_KEY like '%{0}%'", resourceKey);
            }
            else
            {
                dictParam.Add("PageName", pageName);
                sbSql.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
                sbSql.AppendFormat(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_NAME = LR2.PAGE_NAME AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
                sbSql.AppendFormat(" AND LR2.LANGUAGE_ID=~NativeLanguage~ WHERE LR1.PAGE_NAME = ~PageName~ AND LR1.LANGUAGE_ID=~LanguageCode~ AND LR1.RESOURCE_KEY like '%{0}%'", resourceKey);
            }
            using (objReader = DbFactory.ExecuteReader(ConnectionStringKeys.ViewDataSource, sbSql.ToString(), dictParam))
            {
                while (objReader.Read())
                {
                    resourceList.Add(objReader.GetString("RESOURCE_KEY"), objReader.GetString("RESOURCE_VALUE"));
                }
            }

            return resourceList;
        }

        /// <summary>
        /// Populates the user language dictionary.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <param name="sqlParameters">The SQL parameters.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        private static Dictionary<string, string> PopulateUserLanguageDictionary(ref int pageId, string userLanguageCode, string sqlQuery, Dictionary<string, object> sqlParameters, int clientId, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            Dictionary<string, string> languageCodes = new Dictionary<string, string>();
            Dictionary<string, string> baseLanguageCodes = new Dictionary<string, string>();
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string isShowErrorCode = configKeys.GetValue<string>("ShowErrorCode");
            string resourceKey = string.Empty;
            string resourceValue = string.Empty;
            bool success = default(bool);
            string viewConnectionString = string.Empty;
            try
            {
                viewConnectionString = ConnectionStringKeys.ViewDataSource;
                using (DbReader oDBReader = DbFactory.ExecuteReader(viewConnectionString, sqlQuery, sqlParameters))
                {
                    while (oDBReader.Read())
                    {
                        if (pageId == 0)
                            pageId = oDBReader.GetInt("PAGE_ID");
                        resourceKey = FormatResourceKey(pageId, oDBReader.GetInt("RESOURCE_TYPE"), oDBReader.GetString("RESOURCE_KEY"));
                        resourceValue = oDBReader.GetInt("RESOURCE_TYPE").Equals(1) ?
                            string.Format("{0}:{1}", AppendErrorCode(oDBReader.GetInt("LOCAL_RESOURCE_ID")), oDBReader.GetString("RESOURCE_VALUE")) :
                            oDBReader.GetString("RESOURCE_VALUE");
                        if (isShowErrorCode.ToUpper() != "TRUE")
                        {
                            if (resourceValue.StartsWith("rmA-"))
                            {
                                resourceValue = resourceValue.Substring(resourceValue.IndexOf(":") + 1);
                            }
                        }

                        PopulateDictionary(resourceKey, resourceValue, oDBReader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                    }
                }
                if (pageId.Equals(63))
                {
                    string sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE,LANGUAGE_ID FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY IN ('AlreadyOpenedZone','sevenTabAlreadyOpened','threeTabAlreadyOpened')", userLanguageCode);

                    using (DbReader oDBReader = DbFactory.GetDbReader(viewConnectionString, sSQL))
                    {
                        while (oDBReader.Read())
                        {
                            resourceKey = FormatResourceKey(pageId, oDBReader.GetInt("RESOURCE_TYPE"), oDBReader.GetString("RESOURCE_KEY"));
                            if (isShowErrorCode.ToUpper() == "TRUE")
                            {
                                resourceValue = string.Format("{0}:{1}", AppendErrorCode(oDBReader.GetInt("GLOBAL_RESOURCE_ID")), oDBReader.GetString("RESOURCE_VALUE"));
                            }
                            else
                            {
                                resourceValue = oDBReader.GetString("RESOURCE_VALUE");
                            }
                            PopulateDictionary(resourceKey, resourceValue, oDBReader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                        }
                    }
                }

                baseLanguageCodes.ToList().FindAll(x => !languageCodes.ContainsKey(x.Key)).ForEach(keyPair => { languageCodes.Add(keyPair.Key, keyPair.Value); });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return languageCodes;
        }

        /// <summary>
        /// The populate dictionary
        /// </summary>
        private static Action<string, string, Dictionary<string, string>> PopulateDictionary = (key, value, dictionary) => { dictionary.Add(key, value); };

        /// <summary>
        /// The format resource key
        /// </summary>
        private static Func<int, int, string, string> FormatResourceKey = (pageId, reseorceType, resourceKey) => { return string.Format("{0}|^|{1}|^|{2}", pageId, reseorceType, resourceKey); };

        /// <summary>
        /// The append error code
        /// </summary>
        private static Func<int, string> AppendErrorCode = keyId => keyId.Equals(default(int)) ? string.Empty : string.Format("rmA-{0}", keyId);

    }
}
