using Claims.ExtractTool;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Claims.Scheduler.ExtractTool
{
    public class ExtractTool
    {
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ILogger jobLogger;
#pragma warning disable S4487 // Unread "private" fields should be removed
        private readonly ConnectionStrings connectionStringKeys;
#pragma warning restore S4487 // Unread "private" fields should be removed

        public ExtractTool(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.jobLogger = logger;
            this.connectionStringKeys = connectionStrings;

        }

        public string Execute()
        {
            try
            {
                this.parms.Add("RiskmasterAPI", configKeys.GetValue<string>("RiskmasterAPI"));
                this.parms.Add("SearchAPI", configKeys.GetValue<string>("SearchAPI"));
                this.parms.Add("HTTPClientTimeOut", configKeys.GetValue<string>("HTTPClientTimeOut"));
                ExtractToolConsumer consumer = new ExtractToolConsumer();
                consumer.InitiateExtractProcess(this.parms, this.jobLogger);
                return "success";
            }
            catch(Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }
    }
}
