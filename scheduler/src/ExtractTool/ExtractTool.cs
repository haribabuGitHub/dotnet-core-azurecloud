using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.ExtractTool;
using Claims.ExtractTool.Models;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
        
        public ExtractTool(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.jobLogger = logger;
            m_iClientId = Convert.ToInt32(GetValueFromDictionary("clientid"));
            oUserLogin = new UserLogin(GetValueFromDictionary("username"), GetValueFromDictionary("dsn"), Convert.ToInt32(GetValueFromDictionary("clientid")), configKeys, connectionStrings);
        }

        public int Execute()
        {
            try
            {

                this.parms.Add("RiskmasterAPI", configKeys.GetValue<string>("RiskmasterAPI"));
                this.parms.Add("SearchAPI", configKeys.GetValue<string>("SearchAPI"));
                this.parms.Add("DataAnalyticsAPI", configKeys.GetValue<string>("DataAnalyticsAPI"));
                this.parms.Add("HTTPClientTimeOut", configKeys.GetValue<string>("HTTPClientTimeOut"));
                this.parms.Add("LastRunDate", GetLastRunDate());
                languageCode = oUserLogin.objUser.NlsCode;
                ExtractToolConsumer consumer = new ExtractToolConsumer();
                ExtractToolResponse completionResp;
                IDictionary<string, ExtractToolResponse> response = consumer.InitiateExtractProcess(this.parms, this.jobLogger);
                if(response != null && response.TryGetValue("completioncode",out completionResp))
                {
                    completionResp = response["completioncode"];
                    if (completionResp != null && completionResp.CompletionCode == SchedulerJobStatusCodes.CompletedWithErrors)
                    {
                        throw new RMAppException();
                    }
                    if (completionResp != null && (completionResp.CompletionCode == SchedulerJobStatusCodes.CompletedWithValidationErrors))
                    {
                        return (int)completionResp.CompletionCode;
                    }
                    if (completionResp != null && (completionResp.CompletionCode == SchedulerJobStatusCodes.Completed))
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

        public void UpdateLastRunDAte()
        {
            string module = GetValueFromDictionary("module");
            string submodule = GetValueFromDictionary("submodule");
            string task = module + "-" + submodule;
            switch (task)
            {
                case "MBR-ENTITY":
                    UpdateLastRunForMBR("ExportDateOnUIForEntity");
                    break;
                case "MBR-CLAIM":
                    UpdateLastRunForMBR("ClaimExportLastRunDate");
                    break;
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
        
        private void UpdateLastRunForMBR(string key)
        {
            this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ExtractTool.UpdateLastRunDate", m_iClientId, languageCode.ToString()) + key);

            Dictionary<string, object> objConfig = GetConfig(out int configId);
            if (objConfig.ContainsKey(key))
            {
                objConfig[key] = DateTime.Now.ToString("yyyyMMdd");
                UpdateConfig(JsonConvert.SerializeObject(objConfig), configId);
            }
        }

        private Dictionary<string, object> GetConfig(out int configId)
        {
            this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ExtractTool.ConfigLastRunDate", m_iClientId, languageCode.ToString()));
            configId = 0;
            Dictionary<string, object> objConfig = new Dictionary<string, object>();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();            
            dictParamns.Add("TASK_TYPE_ID", Convert.ToInt32(GetValueFromDictionary("taskid")));
            dictParamns.Add("SUB_TASK_ID", Convert.ToInt32(GetValueFromDictionary("subtaskid")));
            dictParamns.Add("DSN_ID", oUserLogin.DatabaseId);
            dictParamns.Add("USERID", oUserLogin.UserId);
            string sql = "SELECT CONFIG_ID,CONFIG_JSON FROM DATA_INTEGRATOR_CONFIG WHERE TASK_TYPE_ID=~TASK_TYPE_ID~ AND SUB_TASK_ID = ~SUB_TASK_ID~ AND DSNID=~DSN_ID~ AND USERID=~USERID~ AND IS_DELETED=0";
            using (DbReader reader = DbFactory.ExecuteReader(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sql.ToString(), dictParamns))
            {
                if (reader.Read())
                {
                    string configJson = reader.GetString("CONFIG_JSON");
                    objConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(configJson);
                    configId = reader.GetInt32("CONFIG_ID");
                }
            }
            return objConfig;
        }

        private void UpdateConfig(string config, int configId)
        {
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ExtractTool.SaveLastRunDate", m_iClientId, languageCode.ToString()));
            string sqlins = "UPDATE DATA_INTEGRATOR_CONFIG SET CONFIG_JSON = ~CONFIG_JSON~  WHERE CONFIG_ID=~CONFIG_ID~ ";
            dictParam.Add("CONFIG_JSON", config);
            dictParam.Add("CONFIG_ID", configId);           
            DbFactory.ExecuteNonQuery(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
        }
        private void UpdateLastRunDate()
        {
            string sql = string.Format("UPDATE TM_OPTIONSET SET DTTM_LAST_RUN={0} WHERE OPTIONSET_ID={1}", DateTime.Now.ToString("yyyyMMdd"), GetValueFromDictionary("optionsetid"));
            DbFactory.ExecuteNonQuery(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sql);
        }
        private string GetLastRunDate()
        {
            string sql = string.Format("SELECT DTTM_LAST_RUN FROM TM_OPTIONSET WHERE OPTIONSET_ID={0}", GetValueFromDictionary("optionsetid"));
            string lastRunDate = Convert.ToString(DbFactory.ExecuteScalar(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sql));
            return lastRunDate;
        }
    }
}
