using Claims.Common;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using System.Collections.Generic;

namespace DataAnalytics.Infrastructure.Application
{
    public class Optionset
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
        /// Initializes a new instance of the <see cref="Optionset"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        public Optionset(UserLogin userLogin, ConnectionStrings connectionStrings, int p_iClientId)
        {
            this.connectionStrings = connectionStrings;
            this.objUserLogin = userLogin;
            m_iClientId = p_iClientId;
        }

        /// <summary>
        /// Gets optionset json.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sTaskType">sTaskType.</param>
        /// <returns></returns>
        public string GetOptionsetJson(int iOptionsetId, string sTaskType)
        {          
            int iTaskType = 0;
            iTaskType = GetTaskType(sTaskType);
            Dictionary<string, object>  dictParams = new Dictionary<string, object>();
            dictParams.Add("optionsetid", iOptionsetId);
            dictParams.Add("dsnid", this.objUserLogin.DatabaseId);
            dictParams.Add("tasktype", iTaskType);
            string sSql = "SELECT JSON_STRING FROM TM_OPTIONSET WHERE OPTIONSET_ID = ~optionsetid~ AND DSNID = ~dsnid~ AND TASK_TYPE = ~tasktype~";
            return Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, sSql, dictParams));            
        }

        /// <summary>
        /// Save Optionset json string.
        /// </summary>
        /// <param name="sOptionsetName">sOptionsetName.</param>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="sJsonString">sJsonString.</param>
        /// <param name="sTaskType">sTaskType.</param>
        public void SaveOptionSetJson(string sOptionsetName, int iOptionsetId, string sJsonString, string sTaskType)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(this.connectionStrings.TaskManagerDataSource);
            dbWriter.Tables.Add("TM_OPTIONSET");
            dbWriter.Fields.Add("OPTIONSET_NAME", sOptionsetName);
            dbWriter.Fields.Add("JSON_STRING", sJsonString);
            dbWriter.Fields.Add("DSNID", this.objUserLogin.DatabaseId);
            dbWriter.Fields.Add("TASK_TYPE", this.GetTaskType(sTaskType));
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
        }
        /// <summary>
        /// Get Task Type.
        /// </summary>
        /// <param name="sTaskType">sTaskType.</param>
        /// <returns></returns>
        public int GetTaskType(string sTaskType)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("modulename", sTaskType);
            return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, "SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE SYSTEM_MODULE_NAME=~modulename~", dictParams), this.m_iClientId);            
        }

        /// <summary>
        /// The GetNextOptionsetId
        /// </summary>
        /// <returns>NextOptionsetId</returns>
        public int GetNextOptionsetId()
        {
            return (Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, "SELECT MAX(OPTIONSET_ID) FROM TM_OPTIONSET"), this.m_iClientId) + 1);
        }
    }
}
