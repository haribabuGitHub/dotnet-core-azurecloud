namespace Claims.Scheduler
{
    using System.Collections.Generic;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class ConnectionStringProvider : ISchedulerConnectionStringProvider
    {
        private readonly Dictionary<int, ConnectionStrings> connectionStringsCollection;

        public ConnectionStringProvider(IConfiguration configuration)
        {
            connectionStringsCollection = new Dictionary<int, ConnectionStrings>();
            ConnectionStrings connectionStrings= new ConnectionStrings();
            configuration.GetSection("ConnectionStrings").Bind(connectionStrings);
            this.connectionStringsCollection.Add(0, connectionStrings);
        }

        public Dictionary<int, ConnectionStrings> GetConnectionStrings()
        {
            return connectionStringsCollection;
        }
    }
}
