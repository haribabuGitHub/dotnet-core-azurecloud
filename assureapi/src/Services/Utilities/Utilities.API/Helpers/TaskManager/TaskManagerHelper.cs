// <copyright file="TaskManagerHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Serialization;
    using System.Xml.Xsl;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using NJsonSchema;
    using Quartz;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TaskManager Helper Class.
    /// </summary>
    public partial class TaskManagerHelper
    {
        /// <summary>
        /// Gets the codes list.
        /// </summary>
        /// <param name="tableId">The table identifier.</param>
        /// <param name="connString">The connection string.</param>
        /// <returns>ListDataBindModel list.</returns>
        public List<ListDataBindModel> GetCodesList(int tableId, string connString)
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();
            string sSQL = string.Format("SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID={0} AND CODES_TEXT.LANGUAGE_CODE = 1033 ORDER BY LOWER(CODES.SHORT_CODE)", tableId);
            using DbReader objDbReader = DbFactory.GetDbReader(connString, sSQL);
            while (objDbReader.Read())
            {
                ListDataBindModel objBindList = new ListDataBindModel() { Label = string.Format("{0} - {1}", objDbReader.GetString("SHORT_CODE"), objDbReader.GetString("CODE_DESC")), Value = Conversion.ConvertObjToStr(objDbReader.GetInt("CODE_ID")) };
                lstBindList.Add(objBindList);
            }

            return lstBindList;
        }

        /// <summary>
        /// Gets the policy systems list.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>ListDataBindModel list.</returns>
        public List<ListDataBindModel> GetPolicySystemsList(string connString, int clientId)
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();
            bool isRecordsFound = false;
            string sSQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
            using (DbReader objDbReader = DbFactory.GetDbReader(connString, sSQL))
            {
                while (objDbReader.Read())
                {
                    ListDataBindModel objBindList = new ListDataBindModel() { Label = objDbReader.GetString("POLICY_SYSTEM_NAME"), Value = Conversion.ConvertObjToStr(objDbReader.GetInt("POLICY_SYSTEM_ID")) };
                    isRecordsFound = true;
                    lstBindList.Add(objBindList);
                }
            }

            if (!isRecordsFound)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", clientId));
            }

            return lstBindList;
        }

        /// <summary>
        /// Gets the account list.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>ListDataBindModel list.</returns>
        public List<ListDataBindModel> GetAccountList(string connString, int clientId)
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();
            string sSQL = "SELECT ACCOUNT_ID, ACCOUNT_NAME,IS_EFT_ACCOUNT FROM ACCOUNT ORDER BY ACCOUNT_NAME";
            using DbReader objDbReader = DbFactory.GetDbReader(connString, sSQL);
            while (objDbReader.Read())
            {
                ListDataBindModel objBindList = new ListDataBindModel() { Label = objDbReader.GetString("ACCOUNT_NAME"), Value = Conversion.ConvertObjToStr(objDbReader.GetInt("ACCOUNT_ID")) };
                lstBindList.Add(objBindList);
            }

            return lstBindList;
        }

        /// <summary>
        /// Bind Mark Claim For Deletion List Data.
        /// </summary>
        /// <returns>ListDataBindModel list.</returns>
        public List<ListDataBindModel> BindMarkClaimForDeletionListData()
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();
            ListDataBindModel objBindList = new ListDataBindModel() { Label = "=", Value = "=" };
            lstBindList.Add(objBindList);
            objBindList = new ListDataBindModel() { Label = "<", Value = "<" };
            lstBindList.Add(objBindList);
            objBindList = new ListDataBindModel() { Label = "<=", Value = "<=" };
            lstBindList.Add(objBindList);
            return lstBindList;
        }

        /// <summary>
        /// BindSubTaskListData.
        /// </summary>
        /// <returns>list data of ListDataBindModel model class.</returns>
        public List<TaskType> BindSubTaskListData()
        {
            List<TaskType> lstBindList = new List<TaskType>();
            TaskType objBindList = new TaskType() { Label = "Setup and Populate Data", Value = 1 };
            lstBindList.Add(objBindList);
            objBindList = new TaskType() { Label = "Purge Data", Value = 2 };
            lstBindList.Add(objBindList);
            objBindList = new TaskType() { Label = "Setup;Populate and Purge", Value = 3 };
            lstBindList.Add(objBindList);

            return lstBindList;
        }

        /// <summary>
        /// Binds the list data.
        /// </summary>
        /// <param name="taskName">Name of the task.</param>
        /// <returns>list data of ListDataBindModel model class.</returns>
        public List<ListDataBindModel> BindListData(string taskName)
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();

            switch (taskName.ToLower())
            {
                case "billingschedular":
                    {
                        ListDataBindModel objBindList = new ListDataBindModel() { Label = "Installment", Value = "Installment" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "Invoice", Value = "Invoice" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "Notice", Value = "Notice" };
                        lstBindList.Add(objBindList);
                    }

                    break;
                case "reservebalance":
                    {
                        ListDataBindModel objBindList = new ListDataBindModel() { Label = "Update Current Reserve Amount For All Claims", Value = "1" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "Update Current Reserve Amount For A Specific Claim", Value = "2" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "Update Current Reserve Amount Based On Claim Date", Value = "3" };
                        lstBindList.Add(objBindList);
                    }

                    break;
                case "fdftopdfconverter":
                    {
                        ListDataBindModel objBindList = new ListDataBindModel() { Label = "Number of records", Value = "Number of records" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "Time Duration", Value = "Time Duration" };
                        lstBindList.Add(objBindList);
                    }

                    break;
                case "doctortf":
                    {
                        ListDataBindModel objBindList = new ListDataBindModel() { Label = "File Server", Value = "0" };
                        lstBindList.Add(objBindList);
                        objBindList = new ListDataBindModel() { Label = "DB Server", Value = "1" };
                        lstBindList.Add(objBindList);
                    }

                    break;
            }

            return lstBindList;
        }

        /// <summary>
        /// Binds the LOB list.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <returns>list of ListDataBindModel.</returns>
        public List<ListDataBindModel> BindLOBList(string connString)
        {
            List<ListDataBindModel> lstBindList = new List<ListDataBindModel>();
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT CODES_TEXT.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES_TEXT.CODE_ID FROM GLOSSARY JOIN CODES ON GLOSSARY.TABLE_ID = CODES.TABLE_ID JOIN CODES_TEXT  ");
            sql.Append("ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'LINE_OF_BUSINESS'");
            using (DbReader reader = DbFactory.ExecuteReader(connString, sql.ToString()))
            {
                while (reader.Read())
                {
                    ListDataBindModel objBindList = new ListDataBindModel
                    {
                        Label = Conversion.ConvertObjToStr(reader.GetValue("CODE_DESC")),
                        Value = Conversion.ConvertObjToStr(reader.GetValue("CODE_ID")),
                    };
                    lstBindList.Add(objBindList);
                }
            }

            return lstBindList;
        }

        /// <summary>
        /// Gets the system modulename.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <param name="columnName">columnName.</param>
        /// <returns>system module name.</returns>
        public string GetTaskTypeDetailsByColumnName(long jobId, string taskmanagerConnectionString, string columnName)
        {
            string systemModuleName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "jobId", jobId },
            };
            string sql = $"SELECT {columnName} FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = (SELECT TASK_TYPE_ID FROM TM_SCHEDULE where SCHEDULE_ID = ~jobId~)";

            using (DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams))
            {
                if (reader.Read())
                {
                    systemModuleName = reader.GetString(columnName);
                }
            }

            return systemModuleName;
        }

        /// <summary>
        /// Get All Jobs Dashboard Data.
        /// </summary>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>JobState list.</returns>
        public List<JobState> GetAllJobsDashboardData(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            List<JobState> lstBindList = new List<JobState>();
            string sSQL = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (2,3,4,6)";
            string[] graphLabel = { "Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7" };
            string[] graphDescription =
            {
                "Graph represents the running jobs today, whereas counts designate total counts.",
                "Graph represents the last 7 days the jobs which is completed whereas counts designate total counts.",
                "Graph represents the last 7 days jobs which is partially completed whereas counts designate total counts.",
                "Graph represents the last 7 days aborted jobs whereas counts designate total counts.",
                "Graph represents the last 7 days archived jobs whereas counts designate total counts.",
            };

            DateTime startDateTime = DateTime.Today; ////Today at 00:00:00
            DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); ////Today at 23:59:59
            lstBindList.Add(new JobState()
            {
                IsVisibleInDashboard = true,
                Name = "scheduledtorun",
                Title = "Scheduled Task Today",
                Count = this.GetAllScheduledJobs(connectionStrings, userLogin, configuration).Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Select(y => y.Date).ToList().Count,
            });

            using (DbReader objDbReader = DbFactory.GetDbReader(connectionStrings.TaskManagerDataSource, sSQL))
            {
                int count = 0;
                while (objDbReader.Read())
                {
                    List<DashboardJobData> lstJobData = new List<DashboardJobData>
                    {
                        new DashboardJobData
                        {
                            Data = this.GetWeekJobsCountByJobStatus(objDbReader.GetInt32("JOB_STATE_ID"), connectionStrings, configuration,  userLogin),
                            Label = "Jobs",
                        },
                    };
                    string jobName = objDbReader.GetString("JOB_STATE");
                    JobState objBindList = new JobState()
                    {
                        IsVisibleInDashboard = !jobName.Equals("running", StringComparison.InvariantCultureIgnoreCase),
                        Name = jobName.Trim().Replace(" ", string.Empty).ToLower(),
                        Title = jobName,
                        Count = this.GetJobsCount(objDbReader.GetInt32("JOB_STATE_ID"), connectionStrings.TaskManagerDataSource, configuration, userLogin),
                        GraphData = lstJobData,
                        Description = graphDescription[count],
                        GraphLabel = graphLabel.ToList(),
                    };
                    lstBindList.Add(objBindList);
                    count++;
                }
            }

            List<DashboardJobData> lstArchivedJobData = new List<DashboardJobData>
            {
                new DashboardJobData
                {
                    Data = this.GetWeekJobsCountByJobStatus(0,  connectionStrings,  configuration,  userLogin),
                    Label = "Jobs",
                },
            };

            lstBindList.Add(new JobState()
            {
                IsVisibleInDashboard = true,
                Name = "archivejobs",
                Title = "Total Jobs Executed",
                Count = this.GetJobsCount(0, connectionStrings.TaskManagerDataSource, configuration, userLogin),
                GraphData = lstArchivedJobData,
                Description = graphDescription[4],
                GraphLabel = graphLabel.ToList(),
            });

            return lstBindList;
        }

        /// <summary>
        /// Get DashboardData By TaskType.
        /// </summary>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="taskTypeId">taskTypeId.</param>
        /// <param name="jobsIntervalType">jobsIntervalType.</param>
        /// <returns>object of DashBoardJobData.</returns>
        public DashBoardJobData GetDashboardDataByTaskType(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin, long taskTypeId, string jobsIntervalType)
        {
            DashBoardJobData objDashBoardJobData = new DashBoardJobData();
            int jobsInterval = this.GetInterval(jobsIntervalType);
            string sSQL = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (3,4,6)";
            using (DbReader objDbReader = DbFactory.GetDbReader(connectionStrings.TaskManagerDataSource, sSQL))
            {
                List<int> lstStringData = new List<int>();
                List<JobData> lstJobData = new List<JobData>();
                while (objDbReader.Read())
                {
                    lstStringData.Add(this.GetJobsCountByTaskAndInterval(objDbReader.GetInt32("JOB_STATE_ID"), jobsInterval, connectionStrings, configuration, userLogin, taskTypeId));
                    objDashBoardJobData.FilteredJobsLabel.Add($"{objDbReader.GetString("JOB_STATE")} Jobs");
                    objDashBoardJobData.FilteredJobsName.Add(objDbReader.GetString("JOB_STATE").Replace(" ", string.Empty).Trim().ToLower());
                }

                ////objDashBoardJobData.FilteredJobsName.Add("archivejobs");
                ////objDashBoardJobData.FilteredJobsLabel.Add("Total Jobs Executed");
                ////lstStringData.Add(this.GetJobsCountByTaskAndInterval(0, jobsInterval, connectionStrings, configuration, userLogin, taskTypeId));
                lstJobData.Add(new JobData { Data = lstStringData, Label = this.GetTaskName(taskTypeId, connectionStrings.TaskManagerDataSource) });
                objDashBoardJobData.FilteredJobsData = lstJobData;
            }

            return objDashBoardJobData;
        }

        /// <summary>
        /// Processes the incoming Requests for DA jobs.
        /// </summary>
        /// <param name="objPreferences">Request Model.</param>
        /// <param name="moduleName">moduleName.</param>
        /// <param name="cronExpressionString">the cronExpressionString.</param>
        /// <param name="objUser">User Information.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>List of Errors while processing Request.</returns>
        public List<ApiMessage> ProcessRequest(ref TMModel objPreferences, string moduleName, string cronExpressionString, UserLogin objUser, IConfiguration configKeys, ConnectionStrings connectionStrings)
        {
            List<ApiMessage> listAPIMessage = new List<ApiMessage>();
            Dictionary<string, dynamic> dictParam = new Dictionary<string, dynamic>();
            string dateTime = Conversion.GetOverRideDate(objUser.ClientId, configKeys, connectionStrings).ToShortDateString() + " " + Conversion.GetOverRideDate(objUser.ClientId, configKeys, connectionStrings).ToShortTimeString();
            if (!string.IsNullOrEmpty(cronExpressionString))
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

            if (objPreferences.OptionsetId == 0 && this.CheckIfEntryExists("DATA_INTEGRATOR", objUser.objRiskmasterDatabase.ConnectionString, string.Format(" IS_UX =1 AND UPPER(OPTIONSET_NAME) = '{0}'", objPreferences.OptionSetName.ToUpper())))
            {
                throw new RMAppException(Globalization.GetString("ValidOptionsetExist", objUser.ClientId));
            }

            if (!string.IsNullOrEmpty(objPreferences.XmlSettingsName))
            {
                if (this.CheckIfEntryExists("PARMS_NAME_VALUE", objUser.objRiskmasterDatabase.ConnectionString, "IS_UX =1 AND PARM_NAME = '" + objPreferences.XmlSettingsName + "'"))
                {
                    string sqlins = string.Format("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE_LARGE_TEXT=~XMLSETTINGS~  WHERE IS_UX =1 AND PARM_NAME ='" + objPreferences.XmlSettingsName + "'");
                    dictParam.Add("XMLSETTINGS", objPreferences.OptionSetXml);
                    DbFactory.ExecuteNonQuery(objUser.objRiskmasterDatabase.ConnectionString, sqlins, dictParam);
                }
                else
                {
                    string sqlins = "INSERT INTO PARMS_NAME_VALUE (PARM_CATEGORY,PARM_NAME,PARM_DESC, STR_PARM_VALUE_LARGE_TEXT, ROW_ID, PARM_DATA_TYPE,IS_UX)  VALUES(~XMLCAT~, ~XMLNAME~, ~XMLDESC~, ~XMLSETTINGS~, ~XMLID~, ~XMLTYPE~, ~ISUX~)";
                    string sqlmaxid = "(Select(MAX(ROW_ID) + 1) from PARMS_NAME_VALUE)";
                    int maxid = Convert.ToInt32(DbFactory.ExecuteScalar(objUser.objRiskmasterDatabase.ConnectionString, sqlmaxid));
                    int val = 0;
                    dictParam.Add("XMLCAT", val.ToString());
                    dictParam.Add("XMLNAME", objPreferences.XmlSettingsName);
                    dictParam.Add("XMLDESC", objPreferences.XmlSettingsName + "Settings");
                    dictParam.Add("XMLSETTINGS", objPreferences.OptionSetXml);
                    dictParam.Add("XMLID", maxid.ToString());
                    dictParam.Add("XMLTYPE", "STRING");
                    dictParam.Add("ISUX", 1);
                    DbFactory.ExecuteNonQuery(objUser.objRiskmasterDatabase.ConnectionString, sqlins, dictParam);
                }
            }

            if (objPreferences.OptionsetId <= 0)
            {
                if (objPreferences.XmlSettingsName == "DVSettings")
                {
                    objPreferences.OptionSetName = "Date Validation";
                }
                else if (objPreferences.XmlSettingsName == "CDSettings")
                {
                    objPreferences.OptionSetName = "Claim Deletion";
                }
                else if (objPreferences.XmlSettingsName == "WMSettings")
                {
                    objPreferences.OptionSetName = "WordMergeDocToDocx";
                }

                objPreferences.OptionsetId = this.InsertSettings(objUser.UserId, moduleName, objPreferences.OptionSetName, objPreferences.OptionSetXml, objUser.objRiskmasterDatabase.ConnectionString);
            }
            else
            {
                this.UpdateTaskManagerXML(objPreferences, objUser, moduleName);
            }

            this.SaveTaskmanagerXML(objPreferences, objUser, configKeys, connectionStrings);
            return listAPIMessage;
        }

        /// <summary>
        /// Get Emai lOption List.
        /// </summary>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetEmailOptionList()
        {
            List<TaskType> lstOption = new List<TaskType>
            {
                new TaskType { Label = "When Task executed with Error", Value = 0 },
                new TaskType { Label = "For all Task Status", Value = 1 },
            };

            return lstOption;
        }

        /// <summary>
        /// Gets the date format.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="connString">the connString.</param>
        /// <returns>string value.</returns>
        public string GetDateFormat(UserLogin objUserLogin, string connString)
        {
            string sdateFormat = string.Empty;
            string sql = $"SELECT DATEFORMAT from SYS_LANGUAGES WHERE LANG_ID= {objUserLogin.objUser.NlsCode}";

            using (DbReader objReader = DbFactory.GetDbReader(connString, sql))
            {
                if (objReader.Read())
                {
                    sdateFormat = objReader.GetString("DATEFORMAT");
                }

                objReader.Close();
            }

            return sdateFormat;
        }

        /// <summary>
        /// DA Extract.
        /// </summary>
        /// <param name="xml">"The xml".</param>
        /// /// <param name="objectType">"The object".</param>
        /// <returns>"Returns data".</returns>
        public object ObjectToXML(string xml, Type objectType)
        {
            StringReader strReader = null;
            XmlTextReader xmlReader = null;
            object obj = null;
            try
            {
                strReader = new StringReader(xml);
                XmlSerializer serializer = new XmlSerializer(objectType);
                xmlReader = new XmlTextReader(strReader);
                obj = serializer.Deserialize(xmlReader);
            }
            finally
            {
                if (xmlReader != null)
                {
                    xmlReader.Close();
                }

                if (strReader != null)
                {
                    strReader.Close();
                }
            }

            return obj;
        }

        /// <summary>
        /// Gets the previously saved settings SQL.
        /// </summary>
        /// <param name="optionsetId">Option Set Identifier.</param>
        /// <param name="strParmName">Settings Identifier.</param>
        /// <returns>
        /// Generated SQL to get the saved Settings.
        /// </returns>
        public string GetSQLforSavedXML(int optionsetId = 0, string strParmName = "")
        {
            StringBuilder sql = new StringBuilder();

            if (optionsetId > 0)
            {
                sql.Append(@"SELECT OPTIONSET_NAME, XML_STRING AS SETTINGS_XML, 'edit' FROM DATA_INTEGRATOR ");
                sql.AppendFormat("WHERE OPTIONSET_ID = {0} AND IS_UX =1", optionsetId);
            }
            else
            {
                sql.AppendFormat(@"SELECT NULL, STR_PARM_VALUE_LARGE_TEXT AS SETTINGS_XML, PARM_NAME FROM PARMS_NAME_VALUE WHERE IS_UX =1 AND UPPER(PARM_NAME) IN ('{0}')", strParmName.ToUpper());
            }

            return sql.ToString();
        }

        /// <summary>
        /// Check if entry exists in the Database as per the values specified.
        /// </summary>
        /// <param name="tableName">Table Name.</param>
        /// <param name="connectionString">RMA ConnectionString.</param>
        /// <param name="whereClause">Where Condition.</param>
        /// <returns>Status of the table or row existence.</returns>
        public bool CheckIfEntryExists(string tableName, string connectionString, string whereClause = "")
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
                    if (string.IsNullOrEmpty(whereClause))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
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
        /// <param name="objPreferences">Option Set Preferences.</param>
        /// <param name="objUser">User Information.</param>
        /// <param name="moduleName">the module name.</param>
        public void UpdateTaskManagerXML(TMModel objPreferences, UserLogin objUser, string moduleName)
        {
            this.SaveXML2DB(objUser.UserId, objPreferences.OptionSetName, objPreferences.OptionSetXml, objUser.objRiskmasterDatabase.ConnectionString, moduleName);
        }

        /// <summary>
        /// Get Setting XML.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="parmName">parmName.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="optionSetName">optionSetName.</param>
        /// <returns>string value.</returns>
        public string GetSettingXML(int optionsetId, string parmName, string connectionString, out string optionSetName)
        {
            optionSetName = string.Empty;
            string xml = string.Empty;
            string sql = this.GetSQLforSavedXML(optionsetId, parmName);

            using (DbReader reader = DbFactory.ExecuteReader(connectionString, sql))
            {
                if (reader.Read())
                {
                    xml = Conversion.ConvertObjToStr(reader.GetValue("SETTINGS_XML"));
                    if (optionsetId > 0)
                    {
                        optionSetName = Conversion.ConvertObjToStr(reader.GetValue("OPTIONSET_NAME"));
                    }
                }
            }

            return xml;
        }

        /// <summary>
        /// Save Settings to Task Manager Database.
        /// </summary>
        /// <param name="objJobPreferences">objJobPreferences.</param>
        /// <param name="objUser">objUser.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public void SaveTaskmanagerXML(TMModel objJobPreferences, UserLogin objUser, IConfiguration configKeys, ConnectionStrings connectionStrings)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(objUser, objUser.ClientId, configKeys, connectionStrings);
            XmlDocument objXmlIn = new XmlDocument();
            string taskManagerXml = objJobPreferences.TaskManagerXml;

            if (!string.IsNullOrEmpty(taskManagerXml))
            {
                objXmlIn.LoadXml(taskManagerXml);
                if (objXmlIn.SelectSingleNode("//OptionsetId") != null)
                {
                    objXmlIn.SelectSingleNode("//OptionsetId").InnerText = objJobPreferences.OptionsetId.ToString();
                    XmlNode xmlnode1 = objXmlIn.SelectSingleNode("//TaskName");
                    if (xmlnode1 != null && !xmlnode1.InnerText.Contains("-OP-"))
                    {
                        xmlnode1.InnerText = xmlnode1.InnerText + "-OP-" + objJobPreferences.OptionsetId.ToString();
                    }
                }

                objTaskManager.SaveSettings(objXmlIn);
            }
        }

        /// <summary>
        /// Gets the name of the task.
        /// </summary>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <returns>string value.</returns>
        public string GetTaskName(long taskTypeId, string taskmanagerConnectionString)
        {
            string taskName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "taskTypeId", taskTypeId },
            };
            string sql = "SELECT NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~taskTypeId~";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams);
            if (reader.Read())
            {
                taskName = reader.GetString("NAME");
            }

            return taskName;
        }

        /// <summary>
        /// Get TaskId By TaskName.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="taskmanagerConnectionString">taskmanagerConnectionString.</param>
        /// <returns>long value.</returns>
        public long GetTaskIdByTaskName(string taskType, string taskmanagerConnectionString)
        {
            long taskId = default;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "name", taskType },
            };
            string sql = "SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME = ~name~";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams);
            if (reader.Read())
            {
                taskId = reader.GetInt32("TASK_TYPE_ID");
            }

            return taskId;
        }

        /// <summary>
        /// Gets the name of the task.
        /// </summary>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <returns>string list.</returns>
        public List<string> GetTaskStatusList(string taskmanagerConnectionString)
        {
            List<string> lstString = new List<string>();
            string sql = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (1,2,3,4,6)";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql);
            while (reader.Read())
            {
                lstString.Add(reader.GetString("JOB_STATE"));
            }

            return lstString;
        }

        /// <summary>
        /// GetSchema by name.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <returns>object.</returns>
        public object GetSchema(string taskName)
        {
            JsonSchema schema = taskName.Replace(" ", string.Empty).ToLower() switch
            {
                "financialhistoryprocessing" => JsonSchema.FromType<FinancialHistory>(),
                "besscheduler" => JsonSchema.FromType<BesSchedular>(),
                "1099-miscandnec" => JsonSchema.FromType<RM1099>(),
                _ => JsonSchema.FromType<BesSchedular>(),
            };

            return new { properties = schema.ActualProperties.Where(x => x.Key != "_options" && x.Key != "_links").ToDictionary(x => x.Key, x => x.Value) };
        }

        /// <summary>
        /// Get Scheduled Jobs Links.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <param name="links">links.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="url">url.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="jobid">jobid.</param>
        /// <returns>link list.</returns>
        public List<Link> GetScheduledJobsLinks(string taskName, List<Link> links, IConfiguration configuration, IUrlHelper url, bool isHttps, string connectionString, long jobid = 0)
        {
            if (jobid.Equals(0))
            {
                jobid = this.GetTaskIdByTaskName(taskName, connectionString);
            }

            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "fetch",
                Href = CommonFunctions.FormatHref(url.Link("GetJobDetailsView", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Get Scheduled Jobs",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Put.Method,
                Rel = "Update",
                Href = CommonFunctions.FormatHref(url.Link("UpdateJob", null), configuration, isHttps),
                Schema = this.GetSchema(taskName),
                Title = "Update Scheduled Task",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Delete.Method,
                Rel = "Delete",
                Href = CommonFunctions.FormatHref(url.Link("DeleteJob", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Delete Scheduled Task",
            };
            links.Add(link);

            return links;
        }

        /// <summary>
        /// Get JobsLinks.
        /// </summary>
        /// <param name="jobid">jobid.</param>
        /// <param name="links">links.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="url">url.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <returns>link list.</returns>
        public List<Link> GetJobsLinks(long jobid, List<Link> links, IConfiguration configuration, IUrlHelper url, bool isHttps, string connectionString)
        {
            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "self",
                Href = CommonFunctions.FormatHref(url.Link("GetJobDetailsView", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Get Scheduled Jobs",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Put.Method,
                Rel = "Update",
                Href = CommonFunctions.FormatHref(url.Link("UpdateJob", null), configuration, isHttps),
                Schema = new { properties = this.GetSchema(this.GetTaskName(jobid, connectionString)) },
                Title = "Update Scheduled Task",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Delete.Method,
                Rel = "Delete",
                Href = CommonFunctions.FormatHref(url.Link("DeleteJob", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Delete Scheduled Task",
            };
            links.Add(link);

            return links;
        }

        /// <summary>
        /// Get Jobs Formated Response.
        /// </summary>
        /// <param name="returnValue">returnValue.</param>
        /// <param name="jobid">jobid.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="url">url.</param>
        /// <param name="xslJsonTransform">xslJsonTransform.</param>
        /// <returns>object.</returns>
        public dynamic GetJobsFormatedResponse(string returnValue, long jobid, bool isHttps, IConfiguration configuration, ConnectionStrings connectionStringKeys, IUrlHelper url, XslCompiledTransform xslJsonTransform)
        {
            List<Link> links = new List<Link>();
            string formatedData = string.Empty;
            CommonJobDocumentResultMessage commonJobDocumentResultMessage = returnValue.DeserializeXML<CommonJobDocumentResultMessage>();
            string taskTypeText = !string.IsNullOrEmpty(commonJobDocumentResultMessage.Document.Details.TaskTypeText) ? commonJobDocumentResultMessage.Document.Details.TaskTypeText.Replace(" ", string.Empty) : string.Empty;
            if (!string.IsNullOrEmpty(commonJobDocumentResultMessage.Document.Details.SystemModuleName) && !string.IsNullOrEmpty(taskTypeText))
            {
                new TaskManagerHelper().GetJobsLinks(jobid, links, configuration, url, isHttps, connectionStringKeys.TaskManagerDataSource);
                if (commonJobDocumentResultMessage.Document.Details.SystemModuleName.Equals("DAPageAPIRedirection", StringComparison.InvariantCultureIgnoreCase))
                {
                    TaskManagerCommonModel taskManagerCommonModel = new TaskManagerCommonModel();
                    this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, taskManagerCommonModel);
                    taskManagerCommonModel.View = this.GetScheduledTaskView(taskTypeText, xslJsonTransform);
                    return taskManagerCommonModel;
                }
                else
                {
                    switch (taskTypeText.ToLower())
                    {
                        case "besscheduler":
                            {
                                BesSchedular bESSchedular = new BesSchedular
                                {
                                    AdminPassword = commonJobDocumentResultMessage.Document.Details.AdminPassword,
                                    AdminLogin = commonJobDocumentResultMessage.Document.Details.AdminLogin,
                                    FirstTimeExecuteAfterUpgrade = commonJobDocumentResultMessage.Document.Details.FirstTimeExecuteAfterUpgrade,
                                };
                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, bESSchedular);
                                bESSchedular.View = this.GetScheduledTaskView(taskTypeText, xslJsonTransform);
                                return bESSchedular;
                            }

                        case "financialhistoryprocessing":
                            {
                                FinancialHistory financialHistory = new FinancialHistory
                                {
                                    ClaimBasedFinHist = commonJobDocumentResultMessage.Document.Details.ClaimBasedFinHist,
                                    EventBasedFinHist = commonJobDocumentResultMessage.Document.Details.EventBasedFinHist,
                                    ReCreateFinHist = commonJobDocumentResultMessage.Document.Details.ReCreateFinHist,
                                    ZeroBasedFinHist = commonJobDocumentResultMessage.Document.Details.ZeroBasedFinHist,
                                };
                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, financialHistory);
                                return financialHistory;
                            }

                        default:
                            {
                                var jsonSerializerSettings = new JsonSerializerSettings
                                {
                                    Formatting = Newtonsoft.Json.Formatting.Indented,
                                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                                };
                                var interimObject = JsonConvert.DeserializeObject<ExpandoObject>(JsonConvert.SerializeXNode(XDocument.Parse(returnValue)));
                                var myJsonOutput = JsonConvert.SerializeObject(interimObject, jsonSerializerSettings);
                                return Regex.Replace(myJsonOutput, "(?<=\")(@)(?!.*\":\\s )", string.Empty, RegexOptions.IgnoreCase);
                            }
                    }
                }
            }

            return formatedData;
        }

        /// <summary>
        /// Gets the org level list.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <returns>ListData list.</returns>
        public List<ListData> GetOrgLevelList(string connString)
        {
            List<ListData> lstOrganisationLevelData = new List<ListData>();
            string sSQL = "SELECT G.TABLE_ID,GT.TABLE_NAME FROM GLOSSARY G JOIN GLOSSARY_TEXT GT ON G.TABLE_ID = GT.TABLE_ID WHERE G.TABLE_ID IN (1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012)";
            using DbReader objDbReader = DbFactory.GetDbReader(connString, sSQL);
            while (objDbReader.Read())
            {
                ListData objBindList = new ListData() { Label = objDbReader.GetString("TABLE_NAME"), Value = Conversion.ConvertObjToStr(objDbReader.GetInt32("TABLE_ID")) };
                lstOrganisationLevelData.Add(objBindList);
            }

            return lstOrganisationLevelData;
        }

        /// <summary>
        /// Get All Scheduled Jobs.
        /// </summary>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userlogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <returns>datetime list.</returns>
        public List<DateTime> GetAllScheduledJobs(ConnectionStrings connectionStrings, UserLogin userLogin, IConfiguration configuration)
        {
            List<DateTime> lstJobs = new List<DateTime>();
            string subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(NEXT_RUN_DTTM,'0') <> '0'" : "ISNULL(NEXT_RUN_DTTM,'0') <> '0'";
            string sql;
            if (string.Equals(RMConfigurationManager.GetAppSetting(configuration, "ShowNonMigratedTMJobs", userLogin.ClientId), "true", StringComparison.OrdinalIgnoreCase))
            {
                sql = $"SELECT NEXT_RUN_DTTM FROM TM_SCHEDULE WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0";
            }
            else
            {
                sql = $"SELECT NEXT_RUN_DTTM FROM TM_SCHEDULE WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId}";
            }

            using DbReader reader = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, sql);
            while (reader.Read())
            {
                lstJobs.Add(Conversion.ToDate(reader.GetString("NEXT_RUN_DTTM")));
            }

            return lstJobs;
        }

        private void GetTaxIdAndLastName(UserLogin userlogin, ref string taxId, ref string lastName, string sql)
        {
            using DbReader reader = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, sql);
            if (reader.Read())
            {
                taxId = reader.GetString("TAX_ID");
                lastName = reader.GetString("LAST_NAME");
            }
        }

        /// <summary>
        /// Get Scheduled Task View.
        /// </summary>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="xslJsonTransform">xslJsonTransform.</param>
        /// <returns>object.</returns>
        private dynamic GetScheduledTaskView(string taskTypeText, XslCompiledTransform xslJsonTransform)
        {
            XmlDocument viewXmlDoc = new XmlDocument();
            switch (taskTypeText.ToLower())
            {
                case "besscheduler":
                case "historytracking":
                    {
                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanagerxml/BES.xml"));
                    }

                    break;
                case "1099-miscandnec":
                    {
                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanageroptionsetxml/1099-MISCAndNEC.xml"));
                    }

                    break;
            }

            XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
            XsltArgumentList xsltArgs = new XsltArgumentList();
            TMImpl obj2 = new TMImpl(document);
            StringWriter sw = new StringWriter();
            xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
            xslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
            dynamic view = JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
            return view;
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
                sql.Append("INSERT INTO DATA_INTEGRATOR (OPTIONSET_ID, USER_ID, MODULE_NAME, OPTIONSET_NAME,XML_STRING,IS_UX)");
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
        /// <param name="optionSetName">"The name".</param>
        /// <param name="xmlString">"The xml".</param>
        /// <param name="connectionString">"The connection".</param>
        /// <param name="modulename">"The module".</param>
        private void SaveXML2DB(int userId, string optionSetName, string xmlString, string connectionString, string modulename)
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
                dictParam.Add("xmlstring", xmlString);
                sql.Append(" where USER_ID=~userId~");
                dictParam.Add("userId", userId);
                sql.Append(" AND MODULE_NAME=~m_moduleName~");
                dictParam.Add("m_moduleName", modulename);
                sql.Append(" AND OPTIONSET_NAME=~optionSetName~");
                dictParam.Add("optionSetName", optionSetName);
                sql.Append(" AND IS_UX=1");
                DbFactory.ExecuteNonQuery(connectionString, sql.ToString(), dictParam);
            }
        }

        private void AssignCommonData(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStringKeys, List<Link> links, CommonJobDocumentResultMessage commonJobDocumentResultMessage, dynamic data)
        {
            data.TaskManager.SubTaskList = this.BindSubTaskListData();
            data.TaskManager.SendEmailOptionsList = this.GetEmailOptionList();
            data.TaskManager.TaskTypeList = new TaskManagerImplementation().GetTaskList(userLogin, configuration, connectionStringKeys);
            data.Options.Links = links;
            if (links.Where(x => x.Rel.Equals("self")).Select(x => x.Href).Any())
            {
                data.HalLinks.Add("self", new LinkObject(links.Where(x => x.Rel.Equals("self")).Select(x => x.Href).ToList()[0].ToString()));
            }

            data.TaskManager.OptionSetId = commonJobDocumentResultMessage.Document.Details.OptionSetId;
            data.TaskManager.IsDataIntegratorTask = commonJobDocumentResultMessage.Document.Details.IsDataIntegratorTask;
            data.TaskManager.ScheduleId = commonJobDocumentResultMessage.Document.Details.ScheduleId;
            data.TaskManager.CronExpression = commonJobDocumentResultMessage.Document.Details.CronExpression;
            data.TaskManager.SendEmailNotification = commonJobDocumentResultMessage.Document.Details.SendEmailNotification;
            data.TaskManager.SendEmailOptions = commonJobDocumentResultMessage.Document.Details.SendEmailOptions;
            data.TaskManager.SendJobFilesInEmail = commonJobDocumentResultMessage.Document.Details.SendJobFilesInEmail;
            data.TaskManager.SendNotificationTo = commonJobDocumentResultMessage.Document.Details.SendNotificationTo;
            data.TaskManager.SubTaskLabel = commonJobDocumentResultMessage.Document.Details.SubTaskLabel;
            data.TaskManager.TaskLabel = commonJobDocumentResultMessage.Document.Details.TaskLabel;
            data.TaskManager.TaskName = commonJobDocumentResultMessage.Document.Details.TaskName;
            data.TaskManager.SubTaskType = commonJobDocumentResultMessage.Document.Details.SubTaskType;
            data.TaskManager.TaskType = commonJobDocumentResultMessage.Document.Details.TaskType;
            data.TaskManager.TaskTypeText = commonJobDocumentResultMessage.Document.Details.TaskTypeText;
            data.TaskManager.SystemModuleName = commonJobDocumentResultMessage.Document.Details.SystemModuleName;
        }

        private int GetInterval(string type)
        {
            int interval = 7;
            switch (type)
            {
                case "d":
                    {
                        interval = 1;
                    }

                    break;
                case "w":
                    {
                        interval = 7;
                    }

                    break;
                case "m":
                    {
                        interval = 30;
                    }

                    break;
                case "y":
                    {
                        interval = 365;
                    }

                    break;
            }

            return interval;
        }

        /// <summary>
        /// Gets the jobs count.
        /// </summary>
        /// <param name="jobStateId">The job identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <returns>int value.</returns>
        private int GetJobsCount(int jobStateId, string taskmanagerConnectionString, IConfiguration configuration, UserLogin userLogin)
        {
            int count = default;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "jobStateId", jobStateId },
            };

            string sql;
            if (jobStateId.Equals(2))
            {
                sql = "SELECT COUNT(1) JOBS_COUNT FROM TM_JOBS WHERE  TM_JOBS.JOB_STATE_ID = ~jobStateId~ AND IS_UX_JOB=1 ";
            }
            else if (jobStateId.Equals(1))
            {
                if (string.Equals(RMConfigurationManager.GetAppSetting(configuration, "ShowNonMigratedTMJobs", userLogin.ClientId), "true", StringComparison.OrdinalIgnoreCase))
                {
                    sql = $"SELECT COUNT(1) JOBS_COUNT FROM TM_SCHEDULE WHERE SCHEDULE_STATE = ~jobStateId~ AND IS_UX_JOB=1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0";
                }
                else
                {
                    sql = $"SELECT COUNT(1) JOBS_COUNT FROM TM_SCHEDULE WHERE SCHEDULE_STATE = ~jobStateId~ AND IS_UX_JOB=1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId}";
                }
            }
            else
            {
                if (string.Equals(RMConfigurationManager.GetAppSetting(configuration, "ShowNonMigratedTMJobs", userLogin.ClientId), "true", StringComparison.OrdinalIgnoreCase))
                {
                    sql = $"SELECT COUNT(JOB_STATE) JOBS_COUNT FROM TM_JOBS_HIST INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0";
                }
                else
                {
                    sql = $"SELECT COUNT(JOB_STATE) JOBS_COUNT FROM TM_JOBS_HIST INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId}";
                }

                if (!jobStateId.Equals(default))
                {
                    sql = $"{sql} AND TM_JOBS_HIST.JOB_STATE_ID = ~jobStateId~";
                }
            }

            using (DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams))
            {
                if (reader.Read())
                {
                    count = reader.GetInt32("JOBS_COUNT");
                }
            }

            return count;
        }

        private List<int> GetWeekJobsCountByJobStatus(int jobStateId, ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            int[] days = { 1, 2, 3, 4, 5, 6, 7 };
            List<int> lstJobs = new List<int>();
            foreach (var day in days)
            {
                lstJobs.Add(this.GetJobsCountByJobStatus(jobStateId, day, connectionStrings, configuration, userLogin));
            }

            return lstJobs;
        }

        /// <summary>
        /// Get Jobs Count By Job Status.
        /// </summary>
        /// <param name="jobStateId">The job identifier.</param>
        /// <param name="jobsInterval">The jobs interval.</param>
        /// <param name="connectionStrings">The connectionStrings.</param>
        /// <param name="configuration">the configuration.</param>
        /// <param name="userLogin">The userlogin.</param>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <returns>jobs count.</returns>
        private int GetJobsCountByJobStatus(int jobStateId, int jobsInterval, ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin, long taskTypeId = 0)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sql = this.UpdateQuery(jobStateId, userLogin, configuration);

            if (jobStateId > 0)
            {
                if (jobStateId == 1)
                {
                    dictParams.Add("schedule_state", jobStateId);
                    sql += " AND SCHEDULE_STATE = ~schedule_state~";
                }
                else
                {
                    dictParams.Add("jobStateId", jobStateId);
                    sql += " AND JOB_STATE_ID = ~jobStateId~";
                }
            }

            if (taskTypeId > 0)
            {
                dictParams.Add("tasktypeid", taskTypeId);
                sql += " AND TM.TASK_TYPE_ID = ~tasktypeid~";
            }

            List<string> lstJobs = new List<string>();
            using (DbReader reader = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, sql, dictParams))
            {
                while (reader.Read())
                {
                    lstJobs.Add(Conversion.ToDate(reader.GetString("JOBS")).ToString("yyyyMMdd"));
                }
            }

            string endDateTime = Conversion.GetOverRideDate(userLogin.ClientId, configuration, connectionStrings).AddDays(-jobsInterval).ToString("yyyyMMdd");
            return lstJobs.FindAll(x => x.Equals(endDateTime)).ToList().Count;
        }

        private string UpdateQuery(int jobStateId, UserLogin userLogin, IConfiguration configuration)
        {
            string sql;
            string subQuery;
            switch (jobStateId)
            {
                case 2:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(START_DTTM,'0') <> '0'" : "ISNULL(START_DTTM,'0') <> '0'";
                        sql = $"SELECT START_DTTM JOBS FROM TM_JOBS TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND IS_UX_JOB = 1";
                    }

                    break;
                case 1:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(NEXT_RUN_DTTM,'0') <> '0'" : "ISNULL(NEXT_RUN_DTTM,'0') <> '0'";
                        if (string.Equals(RMConfigurationManager.GetAppSetting(configuration, "ShowNonMigratedTMJobs", userLogin.ClientId), "true", StringComparison.OrdinalIgnoreCase))
                        {
                            sql = $"SELECT NEXT_RUN_DTTM JOBS FROM TM_SCHEDULE TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0";
                        }
                        else
                        {
                            sql = $"SELECT NEXT_RUN_DTTM JOBS FROM TM_SCHEDULE TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} ";
                        }
                    }

                    break;
                default:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(END_DTTM,'0') <> '0'" : "ISNULL(END_DTTM,'0') <> '0'";
                        if (string.Equals(RMConfigurationManager.GetAppSetting(configuration, "ShowNonMigratedTMJobs", userLogin.ClientId), "true", StringComparison.OrdinalIgnoreCase))
                        {
                            sql = $"SELECT END_DTTM JOBS FROM TM_JOBS_HIST TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0 ";
                        }
                        else
                        {
                            sql = $"SELECT END_DTTM JOBS FROM TM_JOBS_HIST TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} ";
                        }
                    }

                    break;
            }

            return sql;
        }

        /// <summary>
        /// Get Jobs Count By Job Status.
        /// </summary>
        /// <param name="jobStateId">The job identifier.</param>
        /// <param name="jobsInterval">The jobs interval.</param>
        /// <param name="connectionStrings">The connection string.</param>
        /// <param name="configuration">the configuration.</param>
        /// <param name="userLogin">The userlogin.</param>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <returns>jobs count.</returns>
        private int GetJobsCountByTaskAndInterval(int jobStateId, int jobsInterval, ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin, long taskTypeId = 0)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sql = this.UpdateQuery(jobStateId, userLogin, configuration);

            if (jobStateId > 0)
            {
                if (jobStateId == 1)
                {
                    dictParams.Add("schedule_state", jobStateId);
                    sql += " AND SCHEDULE_STATE = ~schedule_state~";
                }
                else
                {
                    dictParams.Add("jobStateId", jobStateId);
                    sql += " AND JOB_STATE_ID = ~jobStateId~";
                }
            }

            if (taskTypeId > 0)
            {
                dictParams.Add("tasktypeid", taskTypeId);
                sql += " AND TM.TASK_TYPE_ID = ~tasktypeid~";
            }

            List<long> lstJobs = new List<long>();
            using (DbReader reader = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, sql, dictParams))
            {
                while (reader.Read())
                {
                    lstJobs.Add(Conversion.ConvertStrToLong(Conversion.ToDate(reader.GetString("JOBS")).ToString("yyyyMMdd")));
                }
            }

            long endDateTime = Conversion.ConvertStrToLong(Conversion.GetOverRideDate(userLogin.ClientId, configuration, connectionStrings).AddDays(-jobsInterval).ToString("yyyyMMdd"));
            return lstJobs.FindAll(x => x > endDateTime).ToList().Count;
        }
    }
}
