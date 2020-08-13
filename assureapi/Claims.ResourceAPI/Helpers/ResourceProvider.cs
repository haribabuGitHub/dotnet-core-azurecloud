// <copyright file="ResourceProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

   /// <summary>
    /// ResourceProvider class.
    /// </summary>
    public class ResourceProvider
    {
        /// <summary>
        /// The resource cache.
        /// </summary>
        private static Dictionary<string, Dictionary<string, string>> resourceCache = new Dictionary<string, Dictionary<string, string>>();

        /// <summary>
        /// The syn object.
        /// </summary>
        private static object synObj = new object();

        /// <summary>
        /// The s data separator.
        /// </summary>
        private static string[] sDataSeparator = { "|^|" };

        /// <summary>
        /// Gets the resources for page.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">The Page Name.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">Configuration Keys.</param>
        /// <param name="connectionStringKeys">Connection String Keys.</param>
        /// <returns>dictionary value.</returns>
        internal Dictionary<string, string> GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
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
                Dictionary<string, string> resourcesValuesFromDB = SqlHelper.GetResourcesForPage(ref pageId, pageName, userLanguageCode, clientId, configKeys, connectionStringKeys);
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

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>string value.</returns>
        internal string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string griState = SqlHelper.GetGridState(gridId, userLogin,  configKeys, connectionStringKeys);
            return griState;
        }
    }
}
