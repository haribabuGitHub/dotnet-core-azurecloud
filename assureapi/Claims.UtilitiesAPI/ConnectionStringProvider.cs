using Claims.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Claims.UtilitiesAPI
{
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly ConnectionStrings connectionStrings;

        public ConnectionStringProvider(IHttpContextAccessor accessor, IConfiguration configuration)
        {
            connectionStrings = new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(connectionStrings);
        }

        public ConnectionStrings GetConnectionStrings()
        {
            return connectionStrings;
        }
    }
}