// <copyright file="IFormats.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Resources
{
    using Claims.Models;
    using Claims.ResourceAPI.Models.Formats;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// IFormats class.
    /// </summary>
    public interface IFormats
    {
        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>the object of GlobalResourcesHalModel class.</returns>
        public Formats GetFormats(string connectionString, IConfiguration configuration, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys);
    }
}
