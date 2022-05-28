using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ImportTools.Helpers
{
    public static class ConfigServices
    {

        /// <summary>
        /// Inject Services
        /// </summary>
        /// <returns>ServiceProvider</returns>
        public static ServiceProvider ConfigureServices()
        {
            try
            {
                var serviceCollection = new ServiceCollection();
                serviceCollection.AddTransient<ProcessMdb>();

                serviceCollection.AddTransient<ProcessCsv>();
                serviceCollection.AddTransient<ProcessPipeHL>();//sbose34 changes for pipe
                serviceCollection.AddTransient<ProcessText>();//sbose34 added for PPY
                serviceCollection.AddTransient<ProcessMdbCorvel>(); //sbose34 added for corvel changes
                serviceCollection.AddTransient<ProcessPipeCorvel>(); //sbose34 added for PIPE corvel changes
                serviceCollection.AddTransient<ProcessXml>();//sbose34 added for BEAKON
                serviceCollection.AddScoped<IInsertData, InsertData>();
                serviceCollection.AddScoped<IValidateRecord, ValidateRecord>();
                serviceCollection.AddScoped<IDataVerification, DataVerification>();
                serviceCollection.AddScoped<ILoggingProcess, LoggingProcess>();
                serviceCollection.AddScoped<IDiary, DiaryHelper>();
                serviceCollection.AddTransient<Consumer>();


                switch (Globals.DatabaseType)
                {
                    case "Postgre":
                        serviceCollection.AddSingleton<IdatabaseCommonLayer, PostgreDbLayer>();
                        break;

                    case "Mongo":
                        serviceCollection.AddSingleton<IdatabaseCommonLayer, MongoDblayer>();
                        break;
                }
                serviceCollection.AddTransient<Common.ServiceResolver>(serviceProvider => key =>
                {
                    switch (key)
                    {
                        case "MDB":
                            return serviceProvider.GetService<ProcessMdb>();
                        case "CSV":
                            return serviceProvider.GetService<ProcessCsv>();
                        case "PIPE":
                            return serviceProvider.GetService<ProcessCsv>();
                        case "PIPEMULTIPLESPLITS":
                            return serviceProvider.GetService<ProcessPipeHL>(); //sbose34 changes for pipe
                        case "ACCOUNT_NUMBER_LENGTH_10":
                            return serviceProvider.GetService<ProcessText>(); //sbose34 added for PPY
                        case "MDBCORVEL":
                            return serviceProvider.GetService<ProcessMdbCorvel>();//sbose34 added for corvel changes
                        case "PIPECORVEL":
                            return serviceProvider.GetService<ProcessPipeCorvel>();//sbose34 added for PIPE corvel changes
                        case "ACCOUNT_NUMBER_LENGTH_13":
                            return serviceProvider.GetService<ProcessText>(); //sbose34 added for PPY
                        case "XML":
                            return serviceProvider.GetService<ProcessXml>(); //sbose34 added for BEAKON
                        default:
                            Exception ex = new Exception("FileFormat not identified");
                            LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                            throw ex;
                    }
                });
                return serviceCollection.BuildServiceProvider();
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message + " " + ex.InnerException, (int)LoggingProcess.LogType.Error);
                throw;
            }
        }
    }
}
