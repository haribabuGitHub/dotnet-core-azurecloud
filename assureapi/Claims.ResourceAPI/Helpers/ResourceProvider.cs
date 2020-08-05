using Claims.Common;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.ResourceAPI.Helpers
{
    public class ResourceProvider
    {
        private static Dictionary<string, Dictionary<string, string>> resourceCache = new Dictionary<string, Dictionary<string, string>>();

        private static object synObj = new object();

        private static string[] sDataSeparator = { "|^|" };

        /// <summary>
        /// Gets the resources for page.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">The Page Name</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">Configuration Keys</param>
        /// <param name="ConnectionStringKeys">Connection String Keys</param>
        /// <returns></returns>
        internal Dictionary<string, string> GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings ConnectionStringKeys)
        {
            Dictionary<string, string> resCacheByKey = null;
            Dictionary<string, string> resources = new Dictionary<string, string>();
            Dictionary<string, string> resCacheByKeyPage = null;
            if (pageId > 0 && resourceCache.ContainsKey(userLanguageCode))
            {
                resCacheByKey = resourceCache[userLanguageCode];

                resCacheByKey = resCacheByKey.Where(res => res.Key.StartsWith(string.Format("{0}|^|", pageId)) && res.Value is string)
                                        .ToDictionary(dict => dict.Key, dict => dict.Value);
                if (resCacheByKey != null && resCacheByKey.Count > 0)
                {
                    resCacheByKey.ToList().ForEach(keyValue => resources.Add(keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Last(), keyValue.Value));
                    return resources;
                }
            }

            lock (synObj)
            {
                bool isPageKeyExit = false;
                Dictionary<string, string> resourcesValuesFromDB = SqlHelper.GetResourcesForPage(ref pageId, pageName, userLanguageCode, clientId, configKeys, ConnectionStringKeys);
                if (resourceCache.ContainsKey(userLanguageCode))
                {
                    resCacheByKey = resourceCache[userLanguageCode];
                    resCacheByKeyPage = resCacheByKey.Where(res => res.Key.StartsWith(string.Format("{0}|^|", pageId)) && res.Value is string).ToDictionary(dict => dict.Key, dict => dict.Value);
                    if (resCacheByKeyPage.Count == 0)
                    {
                        isPageKeyExit = true;
                        resourcesValuesFromDB.ToList().ForEach(keyValue =>
                        {
                            if (!resCacheByKey.ContainsKey(keyValue.Key))
                            {
                                resCacheByKey.Add(keyValue.Key, keyValue.Value);
                            }
                        });
                    }
                }
                else
                {
                    resourceCache.Add(userLanguageCode, resourcesValuesFromDB);
                    isPageKeyExit = true;
                }
                if (isPageKeyExit)
                {
                    resourcesValuesFromDB.ToList().ForEach(keyValue => resources.Add(keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Last(), keyValue.Value));
                }
            }

            return resources;
        }

        internal string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string griState = SqlHelper.GetGridState(gridId, userLogin,  configKeys, connectionStringKeys);
            return griState;

        }
    }
}
