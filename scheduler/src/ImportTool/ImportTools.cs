using Claims.ImportTools;
namespace Claims.Scheduler.ImportTools
{
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using System.Collections.Generic;

    public class ImportTools
    {
        private readonly Dictionary<string, string> parms;
        private readonly Microsoft.Extensions.Logging.ILogger jobLogger;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStrings;
        public ImportTools(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.jobLogger = logger;
            this.configKeys = configuration;
            this.connectionStrings = connectionStrings;
        }

        public string Execute()
        {
            this.parms.Add("RiskmasterAPI", configKeys.GetValue<string>("RiskmasterAPI"));
            this.parms.Add("DataAnalyticsAPI", configKeys.GetValue<string>("DataAnalyticsAPI"));
            this.parms.Add("HTTPClientTimeOut", configKeys.GetValue<string>("HTTPClientTimeOut"));
                ImportToolConsumer ImportToolConsumer = new ImportToolConsumer();
                ImportToolConsumer.InitiateImportProcess(this.parms, this.jobLogger, this.connectionStrings);
            return "success";
        }
    }


}
