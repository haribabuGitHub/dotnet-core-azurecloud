// <copyright file="DataAnalyticsImplementation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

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
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Quartz;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// DataAnalytics Implementation Class.
    /// </summary>
    public class DataAnalyticsImplementation : ITenMisc
    {
        /// <summary>
        /// Processes the incoming Requests for DA jobs.
        /// </summary>
        /// <param name="tMModel">Request Model.</param>
        /// <param name="cronExpressionString">the cronExpressionString.</param>
        /// <param name="cronType">the cron Type.</param>
        /// <param name="objUser">User Information.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>List of Errors while processing Request.</returns>
        public bool ProcessRequest(ref TMModel tMModel, string cronExpressionString, string cronType, UserLogin objUser, IConfiguration configKeys, ConnectionStrings connectionStrings)
        {
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
            string dateTime = Conversion.GetOverRideDate(objUser.ClientId, configKeys, connectionStrings).ToShortDateString() + " " + Conversion.GetOverRideDate(objUser.ClientId, configKeys, connectionStrings).ToShortTimeString();
            if (!string.IsNullOrEmpty(cronExpressionString) && !cronType.Equals("-1"))
            {
                try
                {
                    _ = new CronExpression(cronExpressionString).GetNextValidTimeAfter(Convert.ToDateTime(dateTime)).Value.LocalDateTime;
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("invalidCronExpression", objUser.ClientId));
                }
            }

            if (tMModel.OptionSetId == 0 && this.CheckIfEntryExists("DATA_INTEGRATOR", objUser.objRiskmasterDatabase.ConnectionString, string.Format(" IS_UX_JOB =1 AND UPPER(OPTIONSET_NAME) = '{0}'", tMModel.OptionSetName.ToUpper())))
            {
                throw new RMAppException(Globalization.GetString("ValidOptionsetExist", objUser.ClientId));
            }

            if (!string.IsNullOrEmpty(tMModel.XmlSettingsName))
            {
                if (this.CheckIfEntryExists("PARMS_NAME_VALUE", objUser.objRiskmasterDatabase.ConnectionString, "PARM_NAME = '" + tMModel.XmlSettingsName + "'"))
                {
                    string sqlins = string.Format("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE_LARGE_TEXT=~XMLSETTINGS~  WHERE PARM_NAME ='" + tMModel.XmlSettingsName + "'");
                    dictParam.Add("XMLSETTINGS", tMModel.OptionSetXml);
                    DbFactory.ExecuteNonQuery(objUser.objRiskmasterDatabase.ConnectionString, sqlins, dictParam);
                }
                else
                {
                    string sqlins = "INSERT INTO PARMS_NAME_VALUE (PARM_CATEGORY,PARM_NAME,PARM_DESC, STR_PARM_VALUE_LARGE_TEXT, ROW_ID, PARM_DATA_TYPE)  VALUES(~XMLCAT~, ~XMLNAME~, ~XMLDESC~, ~XMLSETTINGS~, ~XMLID~, ~XMLTYPE~)";
                    string sqlmaxid = "(Select(MAX(ROW_ID) + 1) from PARMS_NAME_VALUE)";
                    int maxid = Convert.ToInt32(DbFactory.ExecuteScalar(objUser.objRiskmasterDatabase.ConnectionString, sqlmaxid));
                    int val = 0;
                    dictParam.Add("XMLCAT", val.ToString());
                    dictParam.Add("XMLNAME", tMModel.XmlSettingsName);
                    dictParam.Add("XMLDESC", tMModel.XmlSettingsName + "Settings");
                    dictParam.Add("XMLSETTINGS", tMModel.OptionSetXml);
                    dictParam.Add("XMLID", maxid.ToString());
                    dictParam.Add("XMLTYPE", "STRING");
                    DbFactory.ExecuteNonQuery(objUser.objRiskmasterDatabase.ConnectionString, sqlins, dictParam);
                }
            }

            if (tMModel.OptionSetId <= 0)
            {
                this.GetOptionSet(tMModel);

                tMModel.OptionSetId = this.InsertSettings(objUser.UserId, tMModel.ModuleName, tMModel.OptionSetName, tMModel.OptionSetXml, objUser.objRiskmasterDatabase.ConnectionString);
            }
            else
            {
                this.UpdateTaskManagerXML(tMModel, objUser);
            }

            this.SaveTaskmanagerXML(tMModel, objUser, configKeys, connectionStrings);
            return true;
        }

        /// <summary>
        /// Gets The option set Name.
        /// </summary>
        /// <param name="tMModel">input Model.</param>
        private void GetOptionSet(TMModel tMModel)
        {
            if (tMModel.XmlSettingsName == "DVSettings")
            {
                tMModel.OptionSetName = "Date Validation";
            }
            else if (tMModel.XmlSettingsName == "CDSettings")
            {
                tMModel.OptionSetName = "Claim Deletion";
            }
            else if (tMModel.XmlSettingsName == "WMSettings")
            {
                tMModel.OptionSetName = "WordMergeDocToDocx";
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

        /// <summary>
        /// Update the Task Manager XML when editing the option set settings.
        /// </summary>
        /// <param name="tMModel">Option Set Preferences.</param>
        /// <param name="objUser">User Information.</param>
        private void UpdateTaskManagerXML(TMModel tMModel, UserLogin objUser)
        {
            this.SaveXML2DB(objUser.UserId, tMModel, objUser.objRiskmasterDatabase.ConnectionString);
        }

        /// <summary>
        /// Save Settings to Task Manager Database.
        /// </summary>
        /// <param name="objJobPreferences">objJobPreferences.</param>
        /// <param name="objUser">objUser.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        private void SaveTaskmanagerXML(TMModel objJobPreferences, UserLogin objUser, IConfiguration configKeys, ConnectionStrings connectionStrings)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(objUser, objUser.ClientId, configKeys, connectionStrings);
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

                objTaskManager.SaveSettings(objXmlIn);
            }
        }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <param name="userId">"The user".</param>
        /// <param name="optionSetName">"The name".</param>
        /// <param name="xml">"The xml".</param>
        /// <param name="connectionString">"The connection".</param>
        /// <returns>The optimistic lock fields.</returns>
        private int InsertSettings(int userId, string moduleName, string optionSetName, string xml, string connectionString)
        {
            int optionSetId = this.GetMaxOptionSetId(connectionString) + 1;
            this.InsertIntoDB(optionSetId, userId, optionSetName, xml, connectionString, moduleName);
            return optionSetId;
        }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <param name="optionSetId">"The option".</param>
        /// <param name="userId">"The user".</param>
        /// <param name="optionSetName">"The name".</param>
        /// <param name="xmlString">"The xml".</param>
        /// <param name="connectionString">"The connection".</param>
        /// <param name="modulename">"The module".</param>
        private void InsertIntoDB(int optionSetId, int userId, string optionSetName, string xmlString, string connectionString, string modulename)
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
                    oparam.Value = optionSetId;
                    oparam.Direction = ParameterDirection.Input;
                    DbParameter oparam1 = odbCommand.CreateParameter();
                    oparam1.SourceColumn = "P_USER_ID";
                    oparam1.Value = userId;
                    oparam1.Direction = ParameterDirection.Input;
                    DbParameter oparam2 = odbCommand.CreateParameter();
                    oparam2.SourceColumn = "P_MODULE_NAME";
                    oparam2.Value = modulename;
                    oparam2.Direction = ParameterDirection.Input;
                    DbParameter oparam3 = odbCommand.CreateParameter();
                    oparam3.SourceColumn = "P_OPTIONSET_NAME";
                    oparam3.Value = optionSetName;
                    oparam3.Direction = ParameterDirection.Input;
                    DbParameter oparam4 = odbCommand.CreateParameter();
                    oparam4.SourceColumn = "P_XML_STRING";
                    oparam4.Value = xmlString;
                    oparam4.Direction = ParameterDirection.Input;
                    DbParameter oparam5 = odbCommand.CreateParameter();
                    oparam5.SourceColumn = "P_INPUT_TYPE";
                    oparam5.Value = 'I';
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
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                StringBuilder sql = new StringBuilder();
                sql.Append("INSERT INTO DATA_INTEGRATOR (OPTIONSET_ID, USER_ID, MODULE_NAME, OPTIONSET_NAME,XML_STRING,IS_UX_JOB)");
                sql.Append(string.Format("VALUES ({0}, {1}, {2}, {3}, {4}, {5})", "~optionSetId~", "~userId~", "~m_moduleName~", "~optionSetName~", "~xmlString~", "~isux~"));
                dictParams.Add("optionSetId", optionSetId);
                dictParams.Add("userId", userId);
                dictParams.Add("m_moduleName", modulename);
                dictParams.Add("optionSetName", optionSetName);
                dictParams.Add("xmlString", xmlString);
                dictParams.Add("isux", 1);
                DbFactory.ExecuteNonQuery(connectionString, sql.ToString(), dictParams);
            }
        }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <param name="connectionString">"The user".</param>
        /// <returns>The optimistic lock fields.</returns>
        private int GetMaxOptionSetId(string connectionString)
        {
            string sql = "SELECT MAX(OPTIONSET_ID) FROM DATA_INTEGRATOR";
            DbReader objReader = DbFactory.GetDbReader(connectionString, sql);
            objReader.Read();
            int id = objReader.GetInt32(0);
            return id;
        }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <param name="userId">"The user".</param>
        /// <param name="tMModel">"The tMModel".</param>
        /// <param name="connectionString">"The connection".</param>
        private void SaveXML2DB(int userId, TMModel tMModel, string connectionString)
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
    }
}
