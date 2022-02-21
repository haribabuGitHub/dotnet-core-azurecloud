using Claims.Db;
using Claims.Models;
using Microsoft.Extensions.Configuration;

namespace Claims.Scheduler.Logger
{
    class JobLogProvider : IJobLogProvider
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        public JobLogProvider(IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;

        }
        public IJobLogger GetJobLogger()
        {
            using DbConnection connection = DbFactory.GetDbConnection(this.connectionStrings.TaskManagerDataSource);
            connection.Open();
            return connection.DatabaseType switch
            {
                eDatabaseType.DBMS_IS_ORACLE => new OracleLogger(this.configuration, this.connectionStrings),
                _ => new SqlLogger(this.configuration, this.connectionStrings),
            };
        }
    }
}