// <copyright file="MTConnectionStringProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI
{
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// MTConnectionStringProvider class.
    /// </summary>
    /// <seealso cref="Claims.Models.IConnectionStringProvider" />
    public class MTConnectionStringProvider : IConnectionStringProvider
    {
        /// <summary>
        /// The mt connection strings.
        /// </summary>
        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;

        /// <summary>
        /// The connection strings.
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="MTConnectionStringProvider"/> class.
        /// </summary>
        /// <param name="accessor">The accessor.</param>
        /// <param name="configuration">The configuration.</param>
        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            if (mtConnectionStrings == null)
            {
                this.LoadConnectionStrings(configuration);
            }

            if (accessor.HttpContext != null)
            {
                StringValues headerClientId = string.Empty;
                accessor.HttpContext.Request.Headers.TryGetValue("ClientId", out headerClientId);
                int host = int.Parse(RMCryptography.DecryptString(headerClientId));
                var connectionStringSet = mtConnectionStrings[host];
                if (connectionStringSet != null)
                {
                    this.connectionStrings = connectionStringSet;
                }
            }
            else
            {
                var connectionStringSet = mtConnectionStrings.First().Value;
                if (connectionStringSet != null)
                {
                    this.connectionStrings = connectionStringSet;
                }
            }
        }

        /// <summary>
        /// Loads the connection strings.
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
                    connection.ViewDataSource = dBReader.GetString("ViewDataSource");
                    connection.TaskManagerDataSource = dBReader.GetString("TaskManagerDataSource");
                    mtConnectionStrings.Add(dBReader.GetInt("Client_id"), connection);
                }
            }
        }

        /// <summary>
        /// Gets the connection strings.
        /// </summary>
        /// <returns>ConnectionStrings model class.</returns>
        public ConnectionStrings GetConnectionStrings()
        {
            return this.connectionStrings;
        }
    }
}
