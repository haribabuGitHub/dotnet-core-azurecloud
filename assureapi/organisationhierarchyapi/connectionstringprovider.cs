// <copyright company="DXC" file="ConnectionStringProvider.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace OrganisationHierarchyAPI
{
    using Claims.Model;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ConnectionString Provider class.
    /// </summary>
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// ConnectionString Provider.
        /// </summary>
        /// <param name="accessor"></param>
        /// <param name="configuration"></param>
        public ConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.connectionStrings = new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(this.connectionStrings);
        }

        /// <summary>
        /// Get ConnectionStrings.
        /// </summary>
        /// <returns></returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }
    }
}