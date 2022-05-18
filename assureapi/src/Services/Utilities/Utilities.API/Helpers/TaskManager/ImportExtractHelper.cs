namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Quartz;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Import-Extract Task Helper class.
    /// </summary>
    public class ImportExtractHelper
    {
        /// <summary>
        /// The user login.
        /// </summary>
        private readonly UserLogin objUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportExtractHelper"/> class.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        public ImportExtractHelper(UserLogin objUserLogin)
        {
            this.objUser = objUserLogin;
        }

        /// <summary>
        /// Saves the task for data exchange modules.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        /// <param name="cronExpressionString">cronExpressionString.</param>
        /// <param name="cronType">cronType.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>true or false.</returns>
        public bool ProcessRequest(ImportExtractOptions tMModel, string cronExpressionString, string cronType, IConfiguration configKeys)
        {
            string dateTime = Conversion.GetOverRideDate(this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings).ToShortDateString() + " " + Conversion.GetOverRideDate(this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings).ToShortTimeString();
            if (!string.IsNullOrEmpty(cronExpressionString) && !cronType.Equals("-1"))
            {
                try
                {
                    _ = new CronExpression(cronExpressionString).GetNextValidTimeAfter(Convert.ToDateTime(dateTime)).Value.LocalDateTime;
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("invalidCronExpression", this.objUser.ClientId));
                }
            }

            this.SaveOptionSetSettings(tMModel);

            if (!string.IsNullOrEmpty(tMModel.SubTaskNameId))
            {
                if (tMModel.SubTaskNameId.ToUpper() == TMConstants.SUBTASK_EXTRACT)
                {
                    tMModel.OptionSetId = this.SaveTMOptionsetForExtract(tMModel);
                }
                else if (tMModel.SubTaskNameId.ToUpper() == TMConstants.SUBTASK_IMPORT)
                {
                    // ADD FOR IMPORT
                }
            }

            this.SaveTaskmanagerXML(tMModel, configKeys);
            return true;
        }

        /// <summary>
        /// Gets optionset config json.
        /// </summary>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">config name.</param>
        /// <param name="optionSetName">objoptionSetNameUser.</param>
        /// <returns>option set config json.</returns>
        public string GetOptionsetConfigJson(int iOptionsetId, string taskTypeText, string subTaskType, ref string configName, out string optionSetName)
        {
            string configJson = string.Empty;
            optionSetName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("optionsetid", iOptionsetId);
            StringBuilder sql = new StringBuilder();

            if (iOptionsetId > 0)
            {
                sql.Append(@"SELECT CONFIG_JSON,OPTIONSET_NAME,'" + configName + "' AS CONFIG_NAME FROM TM_OPTIONSET ");
                sql.AppendFormat("WHERE OPTIONSET_ID = {0} ", iOptionsetId);
            }
            else
            {
                int taskTypeId = this.GetTaskandSubTaskId(taskTypeText, subTaskType, out int subTaskId);
                sql.AppendFormat(@"SELECT CONFIG_JSON, '' AS OPTIONSET_NAME, CONFIG_NAME FROM DATA_INTEGRATOR_CONFIG WHERE TASK_TYPE_ID = {0} AND SUB_TASK_ID = {1}  ", taskTypeId, subTaskId);
                if (!string.IsNullOrEmpty(configName))
                {
                    sql.AppendFormat(@" AND CONFIG_NAME = '{0}'", configName);
                }

                sql.Append(" ORDER BY CONFIG_ID DESC ");
            }

            using (DbReader reader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sql.ToString()))
            {
                if (reader.Read())
                {
                    configJson = Conversion.ConvertObjToStr(reader.GetValue("CONFIG_JSON"));
                    if (iOptionsetId > 0)
                    {
                        optionSetName = Conversion.ConvertObjToStr(reader.GetValue("OPTIONSET_NAME"));
                        configName = Conversion.ConvertObjToStr(reader.GetValue("CONFIG_NAME"));
                    }
                }
            }

            return configJson;
        }

        /// <summary>
        /// GetTaskandSubTaskId.
        /// </summary>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="subTaskTypeId">subTaskTypeId.</param>
        /// <returns>task type id.</returns>
        public int GetTaskandSubTaskId(string taskTypeText, string subTaskType, out int subTaskTypeId)
        {
            int taskTypeId = 0;
            subTaskTypeId = 0;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("TASK_NAME", taskTypeText.Trim());
            dictParams.Add("subTaskType", subTaskType.Trim());
            string sSQL = "SELECT TM_TASK_TYPE.TASK_TYPE_ID, TM_SUB_TASK_TYPE.SUB_TASK_ID FROM TM_TASK_TYPE LEFT OUTER JOIN TM_SUB_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM_SUB_TASK_TYPE.TASK_TYPE_ID AND TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID= ~subTaskType~  WHERE TM_TASK_TYPE.NAME = ~TASK_NAME~ ";
            using DbReader objReader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sSQL, dictParams);
            if (objReader.Read())
            {
                taskTypeId = objReader.GetInt32("TASK_TYPE_ID");
                subTaskTypeId = objReader.GetInt32("SUB_TASK_ID");
            }

            return taskTypeId;
        }

        /// <summary>
        /// GetSubTaskId.
        /// </summary>
        /// <param name="taskTypeId">TaskTypeId.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="subTaskName">subTaskName.</param>
        /// <returns>sub task type id.</returns>
        public int GetSubTaskId(int taskTypeId, string subTaskType, out string subTaskName)
        {
            int subTaskTypeId = 0;
            subTaskName = string.Empty;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("TASK_TYPE_ID", taskTypeId.ToString());
            dictParams.Add("subTaskType", subTaskType.Trim());
            string sSQL = "SELECT TM_SUB_TASK_TYPE.SUB_TASK_ID,TM_SUB_TASK_TYPE.SUB_TASK_NAME FROM TM_SUB_TASK_TYPE WHERE TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID= ~subTaskType~  AND TM_SUB_TASK_TYPE.TASK_TYPE_ID = ~TASK_TYPE_ID~ ";
            using DbReader objReader = DbFactory.ExecuteReader(this.objUser.ConnectionStrings.TaskManagerDataSource, sSQL, dictParams);
            if (objReader.Read())
            {
                subTaskTypeId = objReader.GetInt32("SUB_TASK_ID");
                subTaskName = objReader.GetString("SUB_TASK_NAME");
            }

            return subTaskTypeId;
        }

        /// <summary>
        /// SaveXMLSettings in parms name value table.
        /// </summary>
        /// <param name="tMModel">tMModel.</param>
        private void SaveOptionSetSettings(ImportExtractOptions tMModel)
        {
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
            if (this.CheckIfEntryExists("DATA_INTEGRATOR_CONFIG", this.objUser.ConnectionStrings.TaskManagerDataSource, "TASK_TYPE_ID = " + tMModel.TaskTypeId + " AND SUB_TASK_ID = " + tMModel.SubTaskTypeId + " AND CONFIG_NAME = '" + tMModel.ConfigName + "'"))
            {
                string sqlins = "UPDATE DATA_INTEGRATOR_CONFIG SET CONFIG_JSON = ~CONFIG_JSON~  WHERE TASK_TYPE_ID =  ~TASK_TYPE_ID~  AND SUB_TASK_ID = ~SUB_TASK_ID~ AND CONFIG_NAME = ~CONFIG_NAME~ ";
                dictParam.Add("CONFIG_JSON", tMModel.OptionSetJson);
                dictParam.Add("TASK_TYPE_ID", tMModel.TaskTypeId);
                dictParam.Add("SUB_TASK_ID", tMModel.SubTaskTypeId);
                dictParam.Add("CONFIG_NAME", tMModel.ConfigName);
                DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
            }
            else
            {
                string sqlins = "INSERT INTO DATA_INTEGRATOR_CONFIG (CONFIG_ID,CONFIG_NAME,TASK_TYPE_ID, SUB_TASK_ID, USERID, CONFIG_JSON,IS_DELETED)  VALUES(~CONFIG_ID~, ~CONFIG_NAME~, ~TASK_TYPE_ID~, ~SUB_TASK_TYPE_ID~, ~USERID~, ~CONFIG_JSON~,~IS_DELETED~)";
                string sqlmaxid = "(Select(MAX(CONFIG_ID) + 1) FROM DATA_INTEGRATOR_CONFIG)";

                int maxid = Conversion.CastToType<int>(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlmaxid)), out _);
                if (maxid == 0)
                {
                    maxid++;
                }
                dictParam.Add("CONFIG_ID", maxid);
                dictParam.Add("CONFIG_NAME", tMModel.ConfigName);
                dictParam.Add("TASK_TYPE_ID", tMModel.TaskTypeId);
                dictParam.Add("SUB_TASK_TYPE_ID", tMModel.SubTaskTypeId);
                dictParam.Add("USERID", this.objUser.UserId);
                dictParam.Add("CONFIG_JSON", tMModel.OptionSetJson);
                dictParam.Add("IS_DELETED", 0);
                DbFactory.ExecuteNonQuery(this.objUser.ConnectionStrings.TaskManagerDataSource, sqlins, dictParam);
            }
        }

        /// <summary>
        /// Update the Task Manager XML when editing the option set settings.
        /// </summary>
        /// <param name="tMModel">Option Set Preferences.</param>
        /// <param name="this.objUser">User Information.</param>
        private void UpdateTaskManagerXML(ImportExtractOptions tMModel)
        {
            this.SaveXML2DB(this.objUser.UserId, tMModel, this.objUser.objRiskmasterDatabase.ConnectionString);
        }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <param name="userId">"The user".</param>
        /// <param name="tMModel">"The tMModel".</param>
        /// <param name="connectionString">"The connection".</param>
        private void SaveXML2DB(int userId, ImportExtractOptions tMModel, string connectionString)
        {
            using DbConnection objConn = DbFactory.GetDbConnection(connectionString);
            if (DbFactory.IsOracleDatabase(connectionString))
            {
                try
                {
                    objConn.Open();
                    using DbCommand odbCommand = objConn.CreateCommand();
                    odbCommand.CommandText = "USP_INS_DATA_INTEGRATOR_ORACLE";
                    odbCommand.Connection = objConn;
                    odbCommand.CommandType = CommandType.StoredProcedure;
                    DbParameter oparam = odbCommand.CreateParameter();
                    oparam.SourceColumn = "P_OPTIONSET_ID";
                    oparam.Value = string.Empty;
                    oparam.Direction = ParameterDirection.Input;
                    DbParameter oparam1 = odbCommand.CreateParameter();
                    oparam1.SourceColumn = "P_USER_ID";
                    oparam1.Value = userId;
                    oparam1.Direction = ParameterDirection.Input;
                    DbParameter oparam2 = odbCommand.CreateParameter();
                    oparam2.SourceColumn = "P_MODULE_NAME";
                    oparam2.Value = tMModel.ModuleName;
                    oparam2.Direction = ParameterDirection.Input;
                    DbParameter oparam3 = odbCommand.CreateParameter();
                    oparam3.SourceColumn = "P_OPTIONSET_NAME";
                    oparam3.Value = tMModel.OptionSetName;
                    oparam3.Direction = ParameterDirection.Input;
                    DbParameter oparam4 = odbCommand.CreateParameter();
                    oparam4.SourceColumn = "P_XML_STRING";
                    oparam4.Value = tMModel.OptionSetXml;
                    oparam4.Direction = ParameterDirection.Input;
                    DbParameter oparam5 = odbCommand.CreateParameter();
                    oparam5.SourceColumn = "P_INPUT_TYPE";
                    oparam5.Value = 'U';
                    oparam5.Direction = ParameterDirection.Input;
                    DbParameter oparam6 = odbCommand.CreateParameter();
                    oparam6.SourceColumn = "P_IS_UX";
                    oparam6.Value = 1;
                    oparam6.Direction = ParameterDirection.Input;
                    odbCommand.Parameters.Add(oparam);
                    odbCommand.Parameters.Add(oparam1);
                    odbCommand.Parameters.Add(oparam2);
                    odbCommand.Parameters.Add(oparam3);
                    odbCommand.Parameters.Add(oparam4);
                    odbCommand.Parameters.Add(oparam5);
                    odbCommand.Parameters.Add(oparam6);
                    odbCommand.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("Exception: {0}", ex.ToString());
                }
            }
            else
            {
                StringBuilder sql = new StringBuilder();
                Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
                sql.Append("UPDATE DATA_INTEGRATOR SET XML_STRING=~xmlstring~");
                dictParam.Add("xmlstring", tMModel.OptionSetXml);
                sql.Append(" where USER_ID=~userId~");
                dictParam.Add("userId", userId);
                sql.Append(" AND MODULE_NAME=~m_moduleName~");
                dictParam.Add("m_moduleName", tMModel.ModuleName);
                sql.Append(" AND OPTIONSET_NAME=~optionSetName~");
                dictParam.Add("optionSetName", tMModel.OptionSetName);
                sql.Append(" AND IS_UX_JOB=1");
                DbFactory.ExecuteNonQuery(connectionString, sql.ToString(), dictParam);
            }
        }

        /// <summary>
        /// Check if entry exists in the Database as per the values specified.
        /// </summary>
        /// <param name="tableName">Table Name.</param>
        /// <param name="connectionString">RMA ConnectionString.</param>
        /// <param name="whereClause">Where Condition.</param>
        /// <returns>Status of the table or row existence.</returns>
        private bool CheckIfEntryExists(string tableName, string connectionString, string whereClause = "")
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendFormat(@"SELECT COUNT(1) FROM {0}", tableName);

            if (!string.IsNullOrEmpty(whereClause))
            {
                sql.AppendFormat(" WHERE {0}", whereClause);
            }

            try
            {
                if (Convert.ToInt32(DbFactory.ExecuteScalar(connectionString, sql.ToString())) <= 0)
                {
                    return string.IsNullOrEmpty(whereClause);
                }
                else
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void SaveTaskmanagerXML(ImportExtractOptions objJobPreferences, IConfiguration configKeys)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(this.objUser, this.objUser.ClientId, configKeys, this.objUser.ConnectionStrings);
            XmlDocument objXmlIn = new XmlDocument();
            string taskManagerXml = objJobPreferences.TaskManagerXml;

            if (!string.IsNullOrEmpty(taskManagerXml))
            {
                objXmlIn.LoadXml(taskManagerXml);
                if (objXmlIn.SelectSingleNode("//OptionsetId") != null)
                {
                    objXmlIn.SelectSingleNode("//OptionsetId").InnerText = objJobPreferences.OptionSetId.ToString();
                    XmlNode xmlnode1 = objXmlIn.SelectSingleNode("//TaskName");
                    if (xmlnode1 != null && !xmlnode1.InnerText.Contains("-OP-"))
                    {
                        xmlnode1.InnerText = xmlnode1.InnerText + "-OP-" + objJobPreferences.OptionSetId.ToString();
                    }
                }
                XmlElement objSubModuleElement = objXmlIn.CreateElement("SubModule");
                objSubModuleElement.InnerText = objJobPreferences.SubModule;
                objXmlIn.DocumentElement.AppendChild(objSubModuleElement);
                objTaskManager.SaveSettings(objXmlIn);
            }
        }

        /// <summary>
        /// Saves the option set and returns the option set id.
        /// </summary>
        /// <param name="extractToolOption">extractToolOption.</param>
        /// <param name="this.objUser">user login.</param>
        /// <returns>Option Set Id from Tm_optionset table.</returns>
        private int SaveTMOptionsetForExtract(ImportExtractOptions extractToolOption)
        {
            string sOptionsetName = extractToolOption.OptionSetName;
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
            dictParam.Add(extractToolOption.ModuleName.ToUpper(), extractToolOption.ExtractToolOptionSet);
            string importExtractOptionSetJson = JsonConvert.SerializeObject(dictParam);
            return this.SaveOptionSetJson(sOptionsetName, extractToolOption.OptionSetId, importExtractOptionSetJson, extractToolOption.OptionSetJson, extractToolOption.TaskTypeId );
        }

        /// <summary>
        /// Save Optionset json string.
        /// </summary>
        /// <param name="sOptionsetName">sOptionsetName.</param>
        /// <param name="iOptionsetId">iOptionsetId.</param>
        /// <param name="importExtractOptionSetJson">importExtractOptionSetJson.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="iTaskTypeId">iTaskTypeId.</param>
        /// <param name="this.objUser">usr log in.</param>
        /// <returns>Option Set Id from Tm_optionset table.</returns>
        private int SaveOptionSetJson(string sOptionsetName, int iOptionsetId, string importExtractOptionSetJson, string configJson, int iTaskTypeId)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(this.objUser.ConnectionStrings.TaskManagerDataSource);
            dbWriter.Tables.Add("TM_OPTIONSET");
            dbWriter.Fields.Add("OPTIONSET_NAME", sOptionsetName);
            dbWriter.Fields.Add("JSON_STRING", importExtractOptionSetJson);
            dbWriter.Fields.Add("DSNID" ,this.objUser.DatabaseId);
            dbWriter.Fields.Add("TASK_TYPE", iTaskTypeId);
            dbWriter.Fields.Add("DTTM_LAST_RUN", null);
            dbWriter.Fields.Add("CONFIG_JSON", configJson);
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
            return iOptionsetId;
        }

        /// <summary>
        /// The GetNextOptionsetId.
        /// </summary>
        /// <param name="this.objUser">user log in.</param>
        /// <returns>NextOptionsetId.</returns>
        private int GetNextOptionsetId()
        {
            return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.objUser.ConnectionStrings.TaskManagerDataSource, "SELECT MAX(OPTIONSET_ID) FROM TM_OPTIONSET") ,this.objUser.ClientId) + 1;
        }

       
    }
}
