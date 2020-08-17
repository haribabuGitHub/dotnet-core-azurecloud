// <copyright file="ResourceProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ResourceProvider class.
    /// </summary>
    public class ResourceProvider : IResources
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceProvider"/> class.
        /// </summary>
        public ResourceProvider()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceProvider"/> class.
        /// </summary>
        /// <param name="objUserLogin">the userlogin.</param>
        public ResourceProvider(UserLogin objUserLogin)
        {
            this.userLogin = objUserLogin;
        }

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = default(UserLogin);

        /// <summary>
        /// The cache object.
        /// </summary>
        private static Common.CommonFunctions.CacheTable cacheObject = null;

        /// <summary>
        /// ResourceType ENUM.
        /// </summary>
        public enum ResourceType
        {
            /// <summary>
            /// The inlinemessage.
            /// </summary>
            INLINEMESSAGE = 0,

            /// <summary>
            /// The alertmessage.
            /// </summary>
            ALERTMESSAGE = 1,

            /// <summary>
            /// The errormessage.
            /// </summary>
            ERRORMESSAGE = 3,

            /// <summary>
            /// The toolbartooltip.
            /// </summary>
            TOOLBARTOOLTIP = 4,
        }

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
        public Dictionary<string, string> GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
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
        public string GetGridState(string gridId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string griState = SqlHelper.GetGridState(gridId, this.userLogin, configKeys, connectionStringKeys);
            return griState;
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the object of GlobalResources class.</returns>
        public GlobalResources GetGlobalResources(IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<ResourcesModel> lstGlobalResources = new List<ResourcesModel>();
            GlobalResources globalResources = new GlobalResources();
            string sKey = string.Format("GLOBALRES_{0}_{1}", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString());
            if (object.ReferenceEquals(cacheObject, null))
            {
                cacheObject = new Common.CommonFunctions.CacheTable(this.userLogin.ClientId, configKeys);
            }

            if (cacheObject.ContainsKey(sKey))
            {
                lstGlobalResources = (List<ResourcesModel>)cacheObject[sKey];
            }
            else
            {
                lstGlobalResources = SqlHelper.GetGlobalResourcesByLanguage(this.userLogin, configKeys, connectionStringKeys);
                cacheObject.Add(sKey, lstGlobalResources);
            }

            globalResources.AlertMessages = lstGlobalResources.Where(x => x.ResourceType == Convert.ToInt32(ResourceType.ALERTMESSAGE).ToString()).ToDictionary(x => x.ResourceKey, x => x.ResourceValue);
            globalResources.ErrorMessages = lstGlobalResources.Where(x => x.ResourceType == Convert.ToInt32(ResourceType.ERRORMESSAGE).ToString()).ToDictionary(x => x.ResourceKey, x => x.ResourceValue);
            globalResources.ToolbarTooltip = lstGlobalResources.Where(x => x.ResourceType == Convert.ToInt32(ResourceType.TOOLBARTOOLTIP).ToString()).ToDictionary(x => x.ResourceKey, x => x.ResourceValue);
            globalResources.InlineMessages = lstGlobalResources.Where(x => x.ResourceType == Convert.ToInt32(ResourceType.INLINEMESSAGE).ToString()).ToDictionary(x => x.ResourceKey, x => x.ResourceValue);
            return globalResources;
        }
    }
}
