using Claims.Db;
using Claims.Models;
using Claims.Security.Encryption;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Linq;

namespace Claims.CommonAPI
{
    public class MTConnectionStringProvider : IConnectionStringProvider
    {
        private ConnectionStrings connectionStrings;

        private static IDictionary<int, ConnectionStrings> mtConnectionStrings;

        private readonly IHttpContextAccessor httpContextAccessor;

        public MTConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            httpContextAccessor = accessor;

            if (mtConnectionStrings == null)
            {
                LoadConnectionStrings(configuration);
            }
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

        public ConnectionStrings GetConnectionStrings()
        {
            StringValues headerClientId = string.Empty;
            int host = default;
            try
            {
                this.httpContextAccessor.HttpContext.Request.Headers.TryGetValue("ClientId", out headerClientId);
                host = int.Parse(RMCryptography.DecryptString(headerClientId));
            }
            catch (System.Exception)
            {

            }
            var connectionStringSet = host != 0 ? mtConnectionStrings[host] : mtConnectionStrings.First().Value;
            if (connectionStringSet != null)
            {
                connectionStrings = connectionStringSet;
            }

            return connectionStrings;
        }
    }
}
