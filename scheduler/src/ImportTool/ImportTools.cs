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
        public ImportTools(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.jobLogger = logger;
            this.configKeys = configuration;
        }

        public int Execute()
        {
            this.parms.Add("RiskmasterAPI", configKeys.GetValue<string>("RiskmasterAPI"));
            this.parms.Add("DataAnalyticsAPI", configKeys.GetValue<string>("DataAnalyticsAPI"));
            this.parms.Add("HTTPClientTimeOut", configKeys.GetValue<string>("HTTPClientTimeOut"));
            this.parms.Add("ImportToolAPI", configKeys.GetValue<string>("ImportToolAPI"));
            this.parms.Add("AssureClaimsFileUploadAPI", configKeys.GetValue<string>("AssureClaimsFileUploadAPI"));

            ImportToolConsumer ImportToolConsumer = new ImportToolConsumer();
            int JobCompletionCode = ImportToolConsumer.InitiateImportProcess(this.parms, this.jobLogger);
            return JobCompletionCode;
        }
    }


}
