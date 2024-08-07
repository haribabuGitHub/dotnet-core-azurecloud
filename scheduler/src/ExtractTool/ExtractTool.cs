using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.ExtractTool;
using Claims.ExtractTool.Models;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using Claims.ImportExtract.Models;

namespace Claims.Scheduler.ExtractTool
{
    public class ExtractTool
    {
        private readonly int m_iClientId;
        private int languageCode = 1033;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ILogger jobLogger;        
        private readonly UserLogin oUserLogin;
        private readonly ConnectionStrings connectionStringKeys;
        
        public ExtractTool(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.jobLogger = logger;
            m_iClientId = Convert.ToInt32(GetValueFromDictionary("clientid"));
            oUserLogin = new UserLogin(GetValueFromDictionary("username"), GetValueFromDictionary("dsn"), Convert.ToInt32(GetValueFromDictionary("clientid")), configKeys, connectionStrings);
            this.connectionStringKeys = connectionStrings;
        }

        public int Execute()
        {
            try
            {

                this.parms.Add("RiskmasterAPI", configKeys.GetValue<string>("RiskmasterAPI"));
                this.parms.Add("SearchAPI", configKeys.GetValue<string>("SearchAPI"));
                this.parms.Add("DataAnalyticsAPI", configKeys.GetValue<string>("DataAnalyticsAPI"));
                this.parms.Add("HTTPClientTimeOut", configKeys.GetValue<string>("HTTPClientTimeOut"));
                languageCode = oUserLogin.objUser.NlsCode;
                ExtractToolConsumer consumer = new ExtractToolConsumer();
                ExtractToolResponse completionResp;
                IDictionary<string, ExtractToolResponse> response = consumer.InitiateExtractProcess(this.parms, this.jobLogger, this.connectionStringKeys, this.configKeys);
                if(response != null && response.TryGetValue("completioncode",out completionResp))
                {
                    completionResp = response["completioncode"];
                    if (completionResp != null && completionResp.CompletionCode == SchedulerJobStatusCodes.CompletedWithErrors)
                    {
                        throw new RMAppException();
                    }
                    if (completionResp != null && (completionResp.CompletionCode == SchedulerJobStatusCodes.Completed || completionResp.CompletionCode == SchedulerJobStatusCodes.CompletedWithValidationErrors))
                    {
                            UpdateLastRunDate();
                        return (int)completionResp.CompletionCode;
                    }
                }
                return (int)SchedulerJobStatusCodes.Completed;
            }
            catch(Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }

        private string GetValueFromDictionary(string key)
        {
            if (this.parms.ContainsKey(key))
            {
                return parms[key];
            }
            else
            {
                Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ExtractTool.KeyNotFound", m_iClientId, languageCode.ToString()) + key);
                throw exception;
            }

        }
        
        private void UpdateLastRunDate()
        {
            string sql = string.Format("UPDATE TM_OPTIONSET SET DTTM_LAST_RUN={0} WHERE OPTIONSET_ID={1}", DateTime.Now.ToString("yyyyMMddHHmmss"), GetValueFromDictionary("optionsetid"));
            DbFactory.ExecuteNonQuery(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sql);
        }
    }
}
