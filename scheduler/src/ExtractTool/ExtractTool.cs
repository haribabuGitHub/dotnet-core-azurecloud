using Claims.Db;
using Claims.ExtractTool;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Claims.Scheduler.ExtractTool
{
    public class ExtractTool
    {
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ILogger jobLogger;        
        private readonly UserLogin oUserLogin;
        
        public ExtractTool(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.jobLogger = logger;
            oUserLogin = new UserLogin(GetValueFromDictionary("username"), GetValueFromDictionary("dsn"), Convert.ToInt32(GetValueFromDictionary("clientid")), configKeys, connectionStrings);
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
                UpdateLastRunDAte();
                return "success";
            }
            catch(Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }

        private void UpdateLastRunDAte()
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
                Exception exception = new Exception("Invalid arguments provided.");
                throw exception;
            }

        }
        
        private void UpdateLastRunForMBR(string key)
        {
            this.jobLogger.LogInformation("Updating last run for entity.");            
            Dictionary<string, object> objConfig = GetConfig(out int configId);
            if (objConfig.ContainsKey(key))
            {
                this.jobLogger.LogInformation("got the key in dictionary for entity last run ");
                objConfig[key] = DateTime.Now.ToString("yyyyMMdd");
                UpdateConfig(JsonConvert.SerializeObject(objConfig), configId);

            }
        }

        private Dictionary<string, object> GetConfig(out int configId)
        {
            configId = 0;
            Dictionary<string, object> objConfig = new Dictionary<string, object>();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();            
            dictParamns.Add("TASK_TYPE_ID", Convert.ToInt32(GetValueFromDictionary("taskid")));
            dictParamns.Add("SUB_TASK_ID", Convert.ToInt32(GetValueFromDictionary("subtaskid")));
            dictParamns.Add("DSN_ID", oUserLogin.DatabaseId);
            this.jobLogger.LogInformation("Updating LAst Run Date ");
            string query = "SELECT CONFIG_ID,CONFIG_JSON FROM DATA_INTEGRATOR_CONFIG WHERE TASK_TYPE_ID = " + GetValueFromDictionary("taskid") + " AND SUB_TASK_ID = " + GetValueFromDictionary("subtaskid") + " and dsnid = " + oUserLogin.DatabaseId;
            this.jobLogger.LogInformation("select query is " + query);
            string sql = "SELECT CONFIG_ID,CONFIG_JSON FROM DATA_INTEGRATOR_CONFIG WHERE TASK_TYPE_ID=~TASK_TYPE_ID~ AND SUB_TASK_ID = ~SUB_TASK_ID~ AND DSNID=~DSN_ID~  AND IS_DELETED=0";
            using (DbReader reader = DbFactory.ExecuteReader(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sql.ToString(), dictParamns))
            {
                if (reader.Read())
                {
                    this.jobLogger.LogInformation("Got the config");
                    string configJson = reader.GetString("CONFIG_JSON");
                    objConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(configJson);
                    configId = reader.GetInt32("CONFIG_ID");
                    this.jobLogger.LogInformation("config id is " + configId);
                }
            }
            return objConfig;
        }

        private void UpdateConfig(string config, int configId)
        {
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            this.jobLogger.LogInformation("Updating config for last run date ");
            string query = "UPDATE DATA_INTEGRATOR_CONFIG SET CONFIG_JSON = configjson WHERE CONFIG_ID = " + config;
            this.jobLogger.LogInformation("query is " + query);
            string sqlins = "UPDATE DATA_INTEGRATOR_CONFIG SET CONFIG_JSON = ~CONFIG_JSON~  WHERE CONFIG_ID=~CONFIG_ID~ ";
            dictParam.Add("CONFIG_JSON", config);
            dictParam.Add("CONFIG_ID", configId);           
            DbFactory.ExecuteNonQuery(this.oUserLogin.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
        }
    }
}
