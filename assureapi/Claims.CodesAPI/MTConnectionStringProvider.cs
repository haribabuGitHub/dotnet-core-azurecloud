// <copyright file="MTConnectionStringProvider.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI
{
    using System.Collections.Generic;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// MT Connection String Provider.
    /// </summary>
    public class MTConnectionStringProvider : IConnectionStringProvider
    {
        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="MTConnectionStringProvider"/> class.
        /// MTConnectionStringProvider.
        /// </summary>
        /// <param name="accessor">accessor.</param>
        /// <param name="configuration">configuration.</param>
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

        /// <summary>
        /// Get Connection Strings.
        /// </summary>
        /// <returns>ConnectionStrings.</returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }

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
                    connection.ViewDataSource = dBReader.GetString("ViewDataSource");
                    connection.TaskManagerDataSource = dBReader.GetString("TaskManagerDataSource");
                    mtConnectionStrings.Add(dBReader.GetInt("Client_id"), connection);
                }
            }
        }
    }
}
