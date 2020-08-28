// <copyright file="ResourceProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using Claims.Common;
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
        /// Gets the local resources for page.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <returns></returns>
        public Dictionary<string, object> GetLocalResourcesForPage(string connectionString, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings, int pageId, string pageName, string userLanguageCode)
        {
            using (LocalCache localCache = new LocalCache(connectionString, clientId, configuration, connectionStrings))
            {
                Dictionary<string, object> localResource = null;
                string sKey = string.Format("local_{0}_{1}_{2}", pageId, clientId, userLanguageCode);
                localResource = localCache.GetLocalResourcesByPage(sKey, pageId, pageName, userLanguageCode);
                return localResource;
            }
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
        /// <param name="connectionString"></param>
        /// <param name="configuration"></param>
        /// <param name="format">The format.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>
        /// the object of GlobalResourcesHalModel class.
        /// </returns>
        public GlobalResources GetGlobalResources(string connectionString, IConfiguration configuration, string format, int start, int pageSize, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, object> globalResource = new Dictionary<string, object>();
            ResourceHelper helper = new ResourceHelper();
            GlobalResources globalResourcesHalModel = new GlobalResources();

            using (LocalCache localCache = new LocalCache(connectionString, userLogin.ClientId, configuration, connectionStringKeys))
            {
                string sKey = string.Format("global_{0}_{1}", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
                globalResource = localCache.GetGlobalResources(sKey, userLogin.objUser.NlsCode);
            }

            switch (format)
            {
                case "all":
                    {
                        globalResourcesHalModel.Embedded.GlobalResources = globalResource;
                    }

                    break;
                default:
                    {
                        HalResources objResources = helper.FormatResourceResonse(globalResource, start, pageSize, request, configuration, httpContextAccessor);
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
