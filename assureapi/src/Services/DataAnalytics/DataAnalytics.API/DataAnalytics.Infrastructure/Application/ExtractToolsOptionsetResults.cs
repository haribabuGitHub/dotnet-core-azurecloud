// <copyright file="ExtractToolsOptionsetResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Security;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DataAnalytics.Application.Models;
using Claims.Models;
using CCL = Claims.CoreLib;
using Claims.Db;
using Claims.Common;

namespace DataAnalytics.Infrastructure.Application
{
    /// <summary>
    /// Class for extract tools optionset settings.
    /// </summary>
    public class ExtractToolsOptionsetResults
    {
        /// <summary>
        /// connectionStrings 
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        /// <summary>
        /// Client ID for multi-tenant environment, cloud
        /// </summary>
        private readonly int m_iClientId = 0;
        /// <summary>
        /// The object user login.
        /// </summary>
        private readonly UserLogin objUserLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractToolsOptionsetResults"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        public ExtractToolsOptionsetResults(UserLogin userLogin, ConnectionStrings connectionStrings,int p_iClientId)
        {   
            this.connectionStrings = connectionStrings;
            this.objUserLogin = userLogin;
            m_iClientId = p_iClientId;

        }
             
        /// <summary>
        /// SaveOptionset settings
        /// </summary>
        /// <param name="the object extractToolOptionset"></param>
        /// <returns>Response message</returns>
        public ApiResponse<Results> SaveOptionset(ExtractToolsOptionset extractToolOptionset)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(this.connectionStrings.TaskManagerDataSource);
            string sOptionsetName = extractToolOptionset.OptionsetName;
            int iOptionsetId = extractToolOptionset.OptionSetID;
            string sJsonString = JsonConvert.SerializeObject(extractToolOptionset);
            var jObject = JsonConvert.DeserializeObject<JObject>(sJsonString);
            jObject.Property("OptionSetID").Remove();
            jObject.Property("OptionsetName").Remove();
            sJsonString = jObject.ToString();

            dbWriter.Tables.Add("TM_OPTIONSET");
            dbWriter.Fields.Add("OPTIONSET_NAME", sOptionsetName);

            dbWriter.Fields.Add("JSON_STRING", sJsonString);
            dbWriter.Fields.Add("DSNID", this.objUserLogin.DatabaseId);
            dbWriter.Fields.Add("TASK_TYPE", this.GetTaskType());
            dbWriter.Fields.Add("DTTM_LAST_RUN", null);

            if (iOptionsetId == 0)
            {
                iOptionsetId = this.GetNextOptionsetId();
                dbWriter.Fields.Add("OPTIONSET_ID", iOptionsetId);
            }
            else
            {
                dbWriter.Where.Add("OPTIONSET_ID= " + iOptionsetId);
            }

            dbWriter.Execute();

            Results objResults = new Results();
            Globalization.GetString("dataanalytics.saveoptions", m_iClientId);
            ApiResponse<Results> objTaskResponse = new ApiResponse<Results>()
            {
                Embedded = objResults
            };
            return objTaskResponse;
        }
        /// <summary>
        /// The GetNextOptionsetId
        /// </summary>
        /// <returns>NextOptionsetId</returns>
        private int GetNextOptionsetId()
        {
            return (CCL.Conversion.ConvertObjectToInt(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, "SELECT MAX(OPTIONSET_ID) FROM TM_OPTIONSET")) + 1);
        }

        /// <summary>
        /// The TaskType Name
        /// </summary>
        /// <returns>Task Type</returns>
        private int GetTaskType()
        {
            return CCL.Conversion.ConvertObjectToInt(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, "SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE SYSTEM_MODULE_NAME = 'MBRsettings'"));
        }

    }
}
