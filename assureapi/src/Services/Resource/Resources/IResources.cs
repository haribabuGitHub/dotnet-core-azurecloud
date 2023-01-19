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
        /// Gets the local resources for page.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <returns>the dictionary value.</returns>
        public Dictionary<string, object> GetLocalResourcesForPage(string connectionString, int clientId, IConfiguration configuration, ConnectionStrings connectionStringProvider, int pageId, string pageName, string userLanguageCode);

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
        /// save the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="gridState"> Grid State.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns> Updated Successfully.</returns>
        public bool SaveGridState(string gridId, string gridState, UserLogin userLogin);

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>dynamic value.</returns>
        public object GetGridView(string gridId, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="format">The format.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the object of GlobalResourcesHalModel class.</returns>
        public GlobalResources GetGlobalResources(string connectionString, IConfiguration configuration, string format, int start, int pageSize, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Gets the Last Updated Date.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the object of Last Update Model class.</returns>
        public LastUpdated GetLastUpdated(string connectionString, IConfiguration configuration, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys);
    }
}
