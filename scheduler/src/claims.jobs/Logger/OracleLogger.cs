using Claims.Db;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Sinks.Oracle.Columns;
using System.Collections.ObjectModel;
using System.Data;

namespace Claims.Scheduler.Logger
{
    class OracleLogger : IJobLogger
    {
        private readonly ConnectionStrings connectionString;
        private readonly IConfiguration configuration;

        public OracleLogger(IConfiguration configuration, ConnectionStrings connectionString)
        {
            this.connectionString = connectionString;
            this.configuration = configuration;
        }

        public Microsoft.Extensions.Logging.ILogger GenerateJobLogger(int jobId)
        {
            ColumnOptions columnOptions = new ColumnOptions
            {
                AdditionalDataColumns = new Collection<DataColumn> {
                new DataColumn { DataType = typeof(int), ColumnName = "JOB_ID" }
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

            var serilogLogger = loggerConfiguration.WriteTo.Oracle(cfg =>
             cfg.WithSettings(connectionString: nativeConnectionString, columnOptions: columnOptions, tableSpaceAndTableName: "SCHEDULER_JOB_LOGS")
           .UseBurstBatch()
           .CreateSink())
       .CreateLogger();
            SerilogLoggerProvider serilogLoggerProvider = new SerilogLoggerProvider(serilogLogger);
            Microsoft.Extensions.Logging.ILogger jobLogger = serilogLoggerProvider.CreateLogger("jobLogger");
            return jobLogger;
        }
    }
}