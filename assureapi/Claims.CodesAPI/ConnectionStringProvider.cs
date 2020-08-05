// <copyright file="ConnectionStringProvider.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI
{
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Connection String Provider.
    /// </summary>
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionStringProvider"/> class.
        /// </summary>
        /// <param name="accessor">accessor.</param>
        /// <param name="configuration">configuration.</param>
        public ConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.connectionStrings = new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(this.connectionStrings);
        }

        /// <summary>
        /// Get Connection Strings.
        /// </summary>
        /// <returns>ConnectionStrings.</returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }
    }
}
