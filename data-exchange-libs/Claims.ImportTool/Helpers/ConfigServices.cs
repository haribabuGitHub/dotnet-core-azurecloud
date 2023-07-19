using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ImportTools.Helpers
{
    //sbose34 converts static class to non static class
    public class ConfigServices
    {

        /// <summary>
        /// Inject Services
        /// </summary>
        /// <returns>ServiceProvider</returns>
        /// //sbose34 added a paramter Globals class
        public static ServiceProvider ConfigureServices(Globals Globals)
        {
            try
            {
                var serviceCollection = new ServiceCollection();
                serviceCollection.AddSingleton(Globals); //sbose34 added a singleton method of Globals class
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

                switch (Globals.DatabaseType.ToUpper())
                {
                    case "POSTGRE":
                        serviceCollection.AddSingleton<IdatabaseCommonLayer, PostgreDbLayer>();
                        break;

                    case "MONGO":
                        serviceCollection.AddSingleton<IdatabaseCommonLayer, MongoDblayer>();
                        break;
                }
                serviceCollection.AddTransient<CommonService.ServiceResolver>(serviceProvider => key =>
                {
                    switch (key.ToUpper())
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
                        case "QUERY":
                            return serviceProvider.GetService<ProcessText>(); //sbose34 added for PPY
                        case "CLAIM":
                            return serviceProvider.GetService<ProcessText>();
                        default:
                            Exception ex = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.FileFormatError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                            LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                            throw ex;
                    }
                });
                return serviceCollection.BuildServiceProvider();
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message + " " + ex.InnerException, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}
