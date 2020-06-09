using Claims.Common;
using Claims.Db;
using Claims.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.ResourceAPI.Helpers
{
    public class SqlHelper
    {
        /// <summary>
        /// Gets the resources for page.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        internal static Dictionary<string, string> GetResourcesForPage(int pageId, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string sSQL = "SELECT LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_ID = ~PAGEID~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            sqlParameters.Add("PAGEID", pageId);
            sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
            sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);

            return PopulateUserLanguageDictionary(pageId, userLanguageCode, sSQL, sqlParameters, clientId, configKeys, ConnectionStringKeys);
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
        private static Dictionary<string, string> PopulateUserLanguageDictionary(int pageId, string userLanguageCode, string sqlQuery, Dictionary<string, object> sqlParameters, int clientId, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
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
