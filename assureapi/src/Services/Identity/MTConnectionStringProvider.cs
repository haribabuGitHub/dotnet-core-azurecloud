using Claims.Db;
using Claims.Models;
using Claims.Security.Encryption;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System.Collections.Generic;

namespace ClaimsAPI
{
    public class MTConnectionStringProvider: IConnectionStringProvider
    {
        private readonly ConnectionStrings connectionStrings;

        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;

        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            if (mtConnectionStrings == null)
            {
                LoadConnectionStrings(configuration);
            }

            StringValues headerClientId = string.Empty;
            accessor.HttpContext.Request.Headers.TryGetValue("ClientId", out headerClientId);
            int host = int.Parse(RMCryptography.DecryptString(headerClientId));
            var connectionStringSet = mtConnectionStrings[host];
            if (connectionStringSet != null)
            {
                connectionStrings = connectionStringSet;
            }
        }

        private static void LoadConnectionStrings(IConfiguration configuration)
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

        public ConnectionStrings GetConnectionStrings()
        {
            return connectionStrings;
        }
    }
}