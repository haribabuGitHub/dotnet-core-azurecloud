using Claims.Common;
using Claims.Db;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace Claims.Cache
{
    /// <summary>
    /// Manages retrieval of all configuration information for the entire Service Layer
    /// </summary>
    public class ConfigurationInfo
    {

        /// <summary>
        /// Constructor for injecting connection string list
        /// </summary>
        /// <param name="configJson">IconfigJson instance</param>
        public ConfigurationInfo(IConfiguration configData, ConnectionStrings connectionStrings)
        {
            this.connectionStrings = connectionStrings;
            configKeys = configData;
        }

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// IConfiguration property
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Gets the specified connection string from appSetting.json file
        /// </summary>
        /// <param name="strConnStringKey">name of the connection string to retrieve from the Web.config file</param>
        /// <param name="iClientId">Client Id whose View Connection string needs to be retrieved</param>
        /// <returns></returns>
        public string GetConnectionString(string strConnStringKey, int iClientId)
        {
            if (iClientId == 0)
            {
                switch (strConnStringKey)
                {
                    case "RMXSecurity":
                        return connectionStrings.RMXSecurity;
                    case "ThirdPartyDataSource":
                        return connectionStrings.ThirdPartyDataSource;
                    case "SessionDataSource":
                        return connectionStrings.SessionDataSource;
                    case "ViewDataSource":
                        return connectionStrings.ViewDataSource;
                    case "TaskManagerDataSource":
                        return connectionStrings.TaskManagerDataSource;
                    case "HistoryDataSource":
                        return connectionStrings.HistoryDataSource;
                    case "MDADataSource":
                        return connectionStrings.MDADataSource;
                    case "ReportServer_ConnectionString":
                        return connectionStrings.ReportServer_ConnectionString;
                    default:
                        return string.Empty;
                }
            }
            
            string sBaseConnString = configKeys.GetValue<string>("rmATenantSecurity");
            CacheCommonFunctions objCommonFunction = new CacheCommonFunctions(configKeys);
            string sConnString = string.Empty;
            Dictionary<string, int> objParams = null;
            try
            {
                if (!objCommonFunction.CheckIfKeyExists(strConnStringKey, iClientId))
                {
                    objParams = new Dictionary<string, int>();
                    objParams.Add("CLIENT_ID", iClientId);
                    string sSQL = String.Format("SELECT {0} FROM CLIENT INNER JOIN CLIENT_DETAIL ON CLIENT.CLIENT_ID = CLIENT_DETAIL.CLIENT_ID WHERE CLIENT_DETAIL.CLIENT_ID={1}", strConnStringKey, "~CLIENT_ID~");
                    object objClientConnString = DbFactory.ExecuteScalar(sBaseConnString, sSQL, objParams);
                    sConnString = Convert.ToString(objClientConnString);
                    objCommonFunction.AddValue2Cache<string>(strConnStringKey, iClientId, sConnString);
                }
                else
                {
                    sConnString = objCommonFunction.RetreiveValueFromCache<string>(strConnStringKey, iClientId);
                }
                return sConnString;
            }
            catch (Exception e)
            {
                return sConnString;
            }
        }

        /// <summary>
        /// Scripting assembly overload for GetConnectionString
        /// </summary>     
        public string GetConnectionString(string strConnStringKey)
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetConnectionString(strConnStringKey, 0);
            }
            else
                throw new Exception("GetConnectionString" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Scripting assembly overload for GetSecurityConnectionString
        /// </summary>     
        public string GetSecurityConnectionString()
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetSecurityConnectionString(0);
            }
            else
                throw new Exception("GetSecurityConnectionString" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Gets the RISKMASTER Security database connection string
        /// </summary>
        /// <returns>RISKMASTER Security database connection string</returns>
        public string GetSecurityConnectionString(int iClientId)
        {
            return GetConnectionString("RMXSecurity", iClientId);
        }

        /// <summary>
        /// Gets the RISKMASTER Security database connection string
        /// </summary>
        /// <returns>RISKMASTER Security database connection string</returns>
        public string GetThridPartyConnectionString(int iClientId)
        {
            return GetConnectionString("ThirdPartyDataSource", iClientId);
        }

        /// <summary>
        /// Scripting assembly overload for GetSessionConnectionString
        /// </summary>     
        public string GetSessionConnectionString()
        {
            if (CacheCommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetSessionConnectionString(0);
            }
            else
                throw new Exception("GetSessionConnectionString" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Gets the RISKMASTER Session database connection string
        /// </summary>
        /// <returns>RISKMASTER Session database connection string</returns>
        public string GetSessionConnectionString(int iClientId)
        {
            return GetConnectionString("SessionDataSource", iClientId);
        }

        /// <summary>
        /// Retrive the View Connection string for the corresponding Client Id
        /// </summary>
        /// <param name="iClientId">Client Id whose View Connection string needs to be retrieved </param>
        /// <returns>View Connection String</returns>
        public string GetViewConnectionString(int iClientId)
        {
            return GetConnectionString("ViewDataSource", iClientId);
        }

        /// <summary>
        /// Retrive the Task Manager Connection string for the corresponding Client Id
        /// </summary>
        /// <param name="iClientId">Client Id whose Task Manager Connection string needs to be retrieved </param>
        /// <returns>Task Manager Connection String</returns>
        public string GetTaskManagerConnectionString(int iClientId)
        {
            return GetConnectionString("TaskManagerDataSource", iClientId);
        }

        /// <summary>
        /// Retrive the History Tracking Connection string for the corresponding Client Id
        /// </summary>
        /// <param name="iClientId">Client Id whose History Tracking Connection string needs to be retrieved </param>
        /// <returns>History Tracking Connection String</returns>
        public string GetHistoryTrackingConnectionString(int iClientId)
        {
            return GetConnectionString("HistoryDataSource", iClientId);
        }

        /// <summary>
        /// Retrive the MDA Connection string for the corresponding Client Id
        /// </summary>
        /// <param name="iClientId">Client Id whose MDA Connection string needs to be retrieved </param>
        /// <returns>MDA Connection String</returns>
        public string GetMDAConnectionString(int iClientId)
        {
            return GetConnectionString("MDADataSource", iClientId);
        }

        /// <summary>
        /// Retrive the View Connection string for the corresponding Client Id
        /// </summary>
        /// <param name="iClientId">Client Id whose View Connection string needs to be retrieved </param>
        /// <returns>View Connection String</returns>
        public string GetReportServerConnectionString(int iClientId)
        {
            return GetConnectionString("ReportServer_ConnectionString", iClientId);
        }
    }
}
