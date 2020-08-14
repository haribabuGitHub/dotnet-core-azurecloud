// <copyright file="connectionstringprovider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI
{
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ConnectionString Provider class.
    /// </summary>
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionStringProvider"/> class.
        /// ConnectionString Provider.
        /// </summary>
        /// <param name="accessor">the accessor</param>
        /// <param name="configuration">the configuration.</param>
        public ConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.connectionStrings = new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(this.connectionStrings);
        }

        /// <summary>
        /// Get ConnectionStrings.
        /// </summary>
        /// <returns>the object of ConnectionStrings class.</returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }
    }
}