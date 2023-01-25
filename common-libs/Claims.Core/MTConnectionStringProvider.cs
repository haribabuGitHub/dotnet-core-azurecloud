namespace Claims.Core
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
        private static readonly object lockObject = new object();
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IConfiguration configuration;
        
        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            this.httpContextAccessor = accessor;
            this.configuration = configuration;
        }

        private static void LoadConnectionStrings(int clientId, IConfiguration configuration)
        {
            if (mtConnectionStrings is object && mtConnectionStrings.ContainsKey(clientId))
            {
                return;
            }

            lock (lockObject)
            {
                if (mtConnectionStrings is object)
                {
                    return;
                }

                mtConnectionStrings = new Dictionary<int, ConnectionStrings>();
                string mtConnctionString = configuration.GetValue<string>("rmATenantSecurity");
                using DbReader dBReader = DbFactory.ExecuteReader(mtConnctionString, "SELECT * FROM CLIENT_DETAIL");
                while (dBReader.Read())
                {
                    ConnectionStrings connection = new ConnectionStrings
                    {
                        RMXSecurity = dBReader.GetString("RMXSecurity"),
                        SessionDataSource = dBReader.GetString("SessionDataSource"),
                        ViewDataSource = dBReader.GetString("ViewDataSource"),
                        TaskManagerDataSource = dBReader.GetString("TaskManagerDataSource"),
                        HistoryDataSource = dBReader.GetString("HistoryDataSource"),
                    };
                    mtConnectionStrings.Add(dBReader.GetInt("Client_id"), connection);
                }
            }
        }

        public ConnectionStrings GetConnectionStrings()
        {
            this.httpContextAccessor.HttpContext.Request.Headers.TryGetValue("ClientId", out StringValues headerClientId);
            int host = int.Parse(RMCryptography.DecryptString(headerClientId));
            LoadConnectionStrings(host, configuration);
            var connectionStringSet = mtConnectionStrings[host];
            if (connectionStringSet != null)
            {
                connectionStrings = connectionStringSet;
            }

            return connectionStrings;
        }
    }
}