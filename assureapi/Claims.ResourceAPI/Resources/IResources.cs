// <copyright file="IResources.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Resources
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// IResources class.
    /// </summary>
    public interface IResources
    {
        /// <summary>
        /// Gets the resources for page.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the dictionary value.</returns>
        public dynamic GetResourcesForPage(int pageId, string pageName, string userLanguageCode, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">the user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the string value.</returns>
        public string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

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
        /// <returns>the object of GlobalResourcesHalModel class.</returns>
        public GlobalResources GetGlobalResources(string format, int start, int pageSize, HttpRequest request, IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys);
    }
}
