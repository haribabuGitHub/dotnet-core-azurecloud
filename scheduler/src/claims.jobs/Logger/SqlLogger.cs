using Claims.Db;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;

namespace Claims.Scheduler.Logger
{
    class SqlLogger : IJobLogger
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionString;

        public SqlLogger(IConfiguration configuration, ConnectionStrings connectionString)
        {
            this.configuration = configuration;
            this.connectionString = connectionString;
        }

        public Microsoft.Extensions.Logging.ILogger GenerateJobLogger(int jobId)
        {
            MSSqlServerSinkOptions sinkOptions = new MSSqlServerSinkOptions
            {
                TableName = "SCHEDULER_JOB_LOGS",
                AutoCreateSqlTable = true
            };
            ColumnOptions columnOptions = new ColumnOptions
            {
                AdditionalColumns = new Collection<SqlColumn> {
                new SqlColumn { DataType = SqlDbType.Int, ColumnName = "JOB_ID" }
                }
            };
            
            using DbConnection dbConnection = DbFactory.GetDbConnection(connectionString.TaskManagerDataSource);
            string nativeConnectionString = dbConnection.TranslateConnectionStringToNative(connectionString.TaskManagerDataSource);
            LoggerConfiguration loggerConfiguration = new LoggerConfiguration()
                .Enrich.WithProperty("JOB_ID", jobId);
            if (configuration.GetValue<bool>("IsLoggingOnConsoleEnabled"))
            {
                loggerConfiguration.WriteTo.Console();
            }

            var serilogLogger = loggerConfiguration.WriteTo.MSSqlServer(
                 connectionString: nativeConnectionString,
                 sinkOptions: sinkOptions,
                 columnOptions: columnOptions,
               appConfiguration: configuration)
           .CreateLogger();

            SerilogLoggerProvider serilogLoggerProvider = new SerilogLoggerProvider(serilogLogger);
            Microsoft.Extensions.Logging.ILogger jobLogger = serilogLoggerProvider.CreateLogger("jobLogger");
            return jobLogger;
        }
    }
}