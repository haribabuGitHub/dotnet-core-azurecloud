// <copyright company="DXC" file="MTConnectionStringProvider.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Claims.OrganisationHierarchyAPI
{
    using System.Collections.Generic;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// MTConnectionStringProvider class.
    /// </summary>
    public class MTConnectionStringProvider : IConnectionStringProvider
    {
        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;

        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="MTConnectionStringProvider"/> class.
        /// </summary>
        /// <param name="accessor">the accessor.</param>
        /// <param name="configuration">the configuration.</param>
        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            if (mtConnectionStrings == null)
            {
                this.LoadConnectionStrings(configuration);
            }

            StringValues headerClientId = string.Empty;
            accessor.HttpContext.Request.Headers.TryGetValue("ClientId", out headerClientId);
            int host = int.Parse(RMCryptography.DecryptString(headerClientId));
            var connectionStringSet = mtConnectionStrings[host];
            if (connectionStringSet != null)
            {
                this.connectionStrings = connectionStringSet;
            }
        }

        /// <inheritdoc/>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }

        /// <summary>
        /// Method will be used to load connection string.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        private void LoadConnectionStrings(IConfiguration configuration)
        {
            mtConnectionStrings = new Dictionary<int, ConnectionStrings>();
            string mtConnctionString = configuration.GetValue<string>("rmATenantSecurity");
            using (DbReader dBReader = DbFactory.ExecuteReader(mtConnctionString, "SELECT * FROM CLIENT_DETAIL"))
            {
                while (dBReader.Read())
                {
                    ConnectionStrings connection = new ConnectionStrings();
                    connection.RMXSecurity = dBReader.GetString("RMXSecurity");
                    connection.SessionDataSource = dBReader.GetString("SessionDataSource");
                    mtConnectionStrings.Add(dBReader.GetInt("Client_id"), connection);
                }
            }
        }
    }
}