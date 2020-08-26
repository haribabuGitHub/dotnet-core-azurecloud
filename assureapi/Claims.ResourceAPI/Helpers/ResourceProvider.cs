// <copyright file="ResourceProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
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
        /// The cache object.
        /// </summary>
        private static Common.CommonFunctions.CacheTable cacheObject = null;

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
        public dynamic GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, string> resCacheByKey = null;
            Dictionary<string, string> resCacheByKeyPage = null;
            string sKey = string.Format("local_{0}_{1}_{2}", pageId, clientId, userLanguageCode);
            var localResource = new ExpandoObject() as IDictionary<string, object>;
            if (object.ReferenceEquals(cacheObject, null))
            {
                cacheObject = new Common.CommonFunctions.CacheTable(clientId, configKeys);
            }

            if (pageId > 0 && cacheObject.ContainsKey(sKey))
            {
                resCacheByKey = (Dictionary<string, string>)cacheObject[sKey];

                resCacheByKey = resCacheByKey.Where(res => res.Key.StartsWith(string.Format("{0}|^|", pageId)) && res.Value is string)
                                        .ToDictionary(dict => dict.Key, dict => dict.Value);
                if (resCacheByKey != null && resCacheByKey.Count > 0)
                {
                    ResourceHelper helper = new ResourceHelper();
                    resCacheByKey.ToList().ForEach(keyValue =>
                       {
                           localResource.Add(
                               !string.IsNullOrEmpty(keyValue.Key) && keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Length > 1
                               ? keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[2] : keyValue.Key, new Resource()
                               {
                                   Description = keyValue.Value,
                                   Type = helper.GetResourceType(ResourceHelper.ResType.LOCAL.ToString(), keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[1]),
                               });
                       }
                );
                    return localResource;
                }
            }

            lock (synObj)
            {
                bool isPageKeyExit = false;
                Dictionary<string, string> resourcesValuesFromDB = SqlHelper.GetResourcesForPage(ref pageId, pageName, userLanguageCode, clientId, configKeys, connectionStringKeys);

                if (cacheObject.ContainsKey(sKey))
                {
                    resCacheByKey = (Dictionary<string, string>)cacheObject[sKey];
                    resCacheByKeyPage = resCacheByKey.Where(res => res.Key.StartsWith(string.Format("{0}|^|", pageId)) && res.Value is string).ToDictionary(dict => dict.Key, dict => dict.Value);
                    if (resCacheByKeyPage.Count == 0)
                    {
                        isPageKeyExit = true;
                        ResourceHelper helper = new ResourceHelper();
                        resourcesValuesFromDB.ToList().ForEach(keyValue =>
                        {
                            if (!resCacheByKey.ContainsKey(keyValue.Key))
                            {
                                localResource.Add(
                                    !string.IsNullOrEmpty(keyValue.Key) && keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Length > 1
                                    ? keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[2] : keyValue.Key, new Resource()
                                    {
                                        Description = keyValue.Value,
                                        Type = helper.GetResourceType(ResourceHelper.ResType.LOCAL.ToString(), keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[1]),
                                    });
                            }
                        });
                    }
                }
                else
                {
                    cacheObject.Add(sKey, resourcesValuesFromDB);
                    isPageKeyExit = true;
                }

                if (isPageKeyExit)
                {
                    ResourceHelper helper = new ResourceHelper();
                    resourcesValuesFromDB.ToList().ForEach(keyValue => localResource.Add(
                        !string.IsNullOrEmpty(keyValue.Key) && keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Length > 1
                        ? keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[2] : keyValue.Key, new Resource()
                        {
                            Description = keyValue.Value,
                            Type = helper.GetResourceType(ResourceHelper.ResType.LOCAL.ToString(), keyValue.Key.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[1]),
                        }));
                }
            }

            return localResource;
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>string value.</returns>
        public string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string griState = SqlHelper.GetGridState(gridId, userLogin, configKeys, connectionStringKeys, true);
            return griState;
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="format">The format.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="request">The request.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>
        /// the object of GlobalResourcesHalModel class.
        /// </returns>
        public GlobalResources GetGlobalResources(string format, int start, int pageSize, HttpRequest request, IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys)
        {
            var globalResource = new ExpandoObject() as IDictionary<string, object>;
            ResourceHelper helper = new ResourceHelper();
            GlobalResources globalResourcesHalModel = new GlobalResources();
            string sKey = string.Format("global_{0}_{1}", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
            if (object.ReferenceEquals(cacheObject, null))
            {
                cacheObject = new Common.CommonFunctions.CacheTable(userLogin.ClientId, configKeys);
            }

            if (cacheObject.ContainsKey(sKey))
            {
                globalResource = (IDictionary<string, object>)cacheObject[sKey];
            }
            else
            {
                globalResource = SqlHelper.GetGlobalResourcesByLanguage(userLogin, configKeys, connectionStringKeys);
                cacheObject.Add(sKey, globalResource);
            }

            switch (format)
            {
                case "ux":
                    {
                        globalResourcesHalModel.Embedded.GlobalResources = globalResource;
                        // globalResourcesHalModel.Links = helper.NoNavigationPage(configKeys, httpContextAccessor);
                    }

                    break;
                default:
                    {
                        HalResources objResources = helper.FormatResourceResonse(globalResource, start, pageSize, request, configKeys, httpContextAccessor);
                        globalResourcesHalModel.Embedded.GlobalResources = objResources.Embedded.PageResources;
                        globalResourcesHalModel.Links = objResources.Links;
                        globalResourcesHalModel.Total = objResources.Total;
                        globalResourcesHalModel.CurrentPageNumber = objResources.CurrentPageNumber;
                        globalResourcesHalModel.Start = objResources.Start;
                        globalResourcesHalModel.Count = objResources.Count;
                    }

                    break;
            }

            return globalResourcesHalModel;
        }
    }
}
