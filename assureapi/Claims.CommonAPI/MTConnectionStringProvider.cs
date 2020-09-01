namespace Claims.CommonAPI
{
    using System.Collections.Generic;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    public class MTConnectionStringProvider : IConnectionStringProvider
    {
        private ConnectionStrings connectionStrings;

        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;
        private static object lockObject = new object();
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IConfiguration configuration;
        
        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.httpContextAccessor = accessor;
            this.configuration = configuration;
        }

        private void LoadConnectionStrings(int clientId)
        {
            if (!object.ReferenceEquals(mtConnectionStrings, null) && mtConnectionStrings.ContainsKey(clientId))
            {
                return;
            }

            lock (lockObject)
            {
                if (!object.ReferenceEquals(mtConnectionStrings, null))
                {
                    return;
                }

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

        public ConnectionStrings GetConnectionStrings()
        {
            StringValues headerClientId = string.Empty;
            this.httpContextAccessor.HttpContext.Request.Headers.TryGetValue("ClientId", out headerClientId);
            int host = int.Parse(RMCryptography.DecryptString(headerClientId));
            LoadConnectionStrings(host);
            var connectionStringSet = mtConnectionStrings[host];
            if (connectionStringSet != null)
            {
                connectionStrings = connectionStringSet;
            }

            return connectionStrings;
        }
    }
}