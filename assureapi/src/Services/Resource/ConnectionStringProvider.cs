// <copyright file="ConnectionStringProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI
{
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ConnectionStringProvider class.
    /// </summary>
    /// <seealso cref="Claims.Models.IConnectionStringProvider" />
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        /// <summary>
        /// The connection strings.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionStringProvider"/> class.
        /// </summary>
        /// <param name="accessor">The accessor.</param>
        /// <param name="configuration">The configuration.</param>
        public ConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.connectionStrings = new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(this.connectionStrings);
        }

        /// <summary>
        /// Gets the connection strings.
        /// </summary>
        /// <returns>object of ConnectionStrings model class.</returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }
    }
}
