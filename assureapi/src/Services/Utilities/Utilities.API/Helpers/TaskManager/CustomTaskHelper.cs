// <copyright file="CustomTaskHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Serialization;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Custom Task Helper class.
    /// </summary>
    public class CustomTaskHelper : ICustomTaskManager
    {
        /// <summary>
        /// page Identifier.
        /// </summary>
        private const int PageIdentifier = 651;

        /// <summary>
        /// CUSTOM TASK.
        /// </summary>
        private const string CUSTOMTASK = "custom";

        /// <summary>
        /// GetConfig.
        /// </summary>
        /// <param name="iTaskTypeId">iTaskTypeId.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>sCustomTaskTypeShortCode.</returns>
        public string GetConfig(int iTaskTypeId, UserLogin objUser)
        {
            string sConfig;
            XmlDocument xmlDocument;
            string sCustomTaskTypeShortCode = string.Empty;
            string querySQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID =" + iTaskTypeId;
            using (DbReader reader = DbFactory.ExecuteReader(objUser.ConnectionStrings.TaskManagerDataSource, querySQL))
            {
                if (reader.Read())
                {
                    sConfig = reader.GetString("CONFIG");
                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(sConfig);
                    XmlNode taskNode = xmlDocument.SelectSingleNode("Task");
                    sCustomTaskTypeShortCode = taskNode.Attributes["CustomTaskType"].Value;
                }
            }

            return sCustomTaskTypeShortCode;
        }

        /// <summary>
        /// ProcessCustomTask.
        /// </summary>
        /// <param name="customTask">customTask.</param>
        /// <param name="objUser">objUser.</param>
        public void ProcessCustomTask(CustomTask customTask, UserLogin objUser)
        {
            string sJobName = this.GetConfig(customTask.TaskManager.TaskType, objUser);
            CustomExtractHelper objCustomExtractHelper = new CustomExtractHelper();

            switch (sJobName.ToUpper())
            {
                case "EXTRACT":
                    objCustomExtractHelper.SaveCustomExtractOptionSet(customTask, objUser);
                    break;
            }
        }

        /// <summary>
        /// Create Task Type.
        /// </summary>
        /// <param name="tasks">the task.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        public bool CreateTaskType(Tasks tasks, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            return this.InsertTaskType(tasks, this.GetTaskXmlByDictionary(tasks), connectionStrings, userLogin);
        }

        /// <summary>
        /// Update Task Type.
        /// </summary>
        /// <param name="tasks">the task.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        public bool UpdateTaskType(Tasks tasks, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            return this.SaveTaskType(tasks.TaskId, tasks, this.GetTaskXmlByDictionary(tasks), connectionStrings, userLogin);
        }

        /// <summary>
        /// Get Task Type.
        /// </summary>
        /// <param name="userLogin">the userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="filterRecord">the filterRecord.</param>
        /// <returns>true/false.</returns>
        public List<TaskTypeOption> GetTaskList(UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, bool filterRecord = false)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Delete Schedule.
        /// </summary>
        /// <param name="scheduledjobIds">the scheduledjobIds.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="tmConnectionString">connectionStringKeys.</param>
        /// <returns>true/false.</returns>
        public bool DeleteSchedule(string scheduledjobIds, UserLogin userLogin, string tmConnectionString)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Run Immediate Schedule.
        /// </summary>
        /// <param name="scheduledjobId">the scheduledjobId.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <returns>true/false.</returns>
        public bool RunImmediateScheduledJob(int scheduledjobId, int clientId, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStringKeys)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Retrieve Job Fille.
        /// </summary>
        /// <param name="jobId">the jobId.</param>
        /// <param name="taskMgrConnectionString">taskMgrConnectionString.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>JobFile.</returns>
        public JobFile RetrieveJobFile(long jobId, string taskMgrConnectionString, int clientId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Delete Custom Task.
        /// </summary>
        /// <param name="taskId">the taskId.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <returns>true/false.</returns>
        public bool DeleteCustomTask(int taskId, string connectionString)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Get Custom TaskList.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <returns>CustomTasks.</returns>
        public CustomTasks GetCustomTaskList(string connectionString)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Get TM Notification StatusList.
        /// </summary>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>TaskTypeList.</returns>
        public List<TaskType> GetTMNotificationStatusList(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            throw new NotImplementedException();
        }

        private bool InsertTaskType(Tasks tasks, string xmlString, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            string taskName = tasks.TaskName;
            if (this.IsDuplicateCustomTask(taskName, connectionStrings.TaskManagerDataSource))
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("duplicateTaskName", PageIdentifier, userLogin));
            }
            else if (tasks.Arguments.Count < 1)
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("addAtleastOneParameter", PageIdentifier, userLogin));
            }

            bool success;
            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource))
            {
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                string sqlmaxid = "(Select(MAX(TASK_TYPE_ID) + 1) from TM_TASK_TYPE)";
                string sQL = "INSERT INTO TM_TASK_TYPE (TASK_TYPE_ID, NAME, DESCRIPTION, CONFIG, DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME, IS_UX_JOB) VALUES(" + Convert.ToInt32(objConn.ExecuteScalar(sqlmaxid)) + ", ~name~, ~description~, ~config~, ~status~, ~modulename~, " + 1 + ")";
                objCommand.Parameters.Clear();
                this.AddInputParameter(taskName, objCommand, "name", "NAME");
                this.AddInputParameter(taskName, objCommand, "description", "DESCRIPTION");
                this.AddInputParameter(xmlString, objCommand, "config", "CONFIG");
                if (tasks.CustomTaskType != null && tasks.CustomTaskType.ShortCode.ToUpper() == "EXTRACT")
                {
                    this.AddInputParameter(-1, objCommand, "status", "DISABLE_DETAILED_STATUS");
                }
                else
                {
                    this.AddInputParameter(0, objCommand, "status", "DISABLE_DETAILED_STATUS");
                }

                this.AddInputParameter(CUSTOMTASK, objCommand, "modulename", "SYSTEM_MODULE_NAME");
                objCommand.CommandText = sQL;
                objCommand.ExecuteNonQuery();
                this.CreateXML(tasks, userLogin);
                success = true;
            }

            return success;
        }

        private void AddInputParameter(object value, DbCommand objCommand, string parameterName, string sourceColumn)
        {
            DbParameter objParam = objCommand.CreateParameter();
            objParam.Direction = ParameterDirection.Input;
            objParam.Value = value;
            objParam.ParameterName = parameterName;
            objParam.SourceColumn = sourceColumn;
            objCommand.Parameters.Add(objParam);
        }

        private void CreateXML(Tasks tasks, UserLogin userLogin)
        {
            XmlDocument xmlDoc = new XmlDocument();
            string sQL;
            Form form = new Form
            {
                Name = tasks.TaskName.Trim().Replace(" ", "_").Replace("  ", "_"),
                Title = tasks.TaskName,
            };
            form.Group.Name = tasks.TaskName.Trim().Replace(" ", "_").Replace("  ", "_");
            form.Group.Title = tasks.TaskName;
            List<Control> lstControl = new List<Control>();
            foreach (KeyValuePair<string, string> entry in tasks.Arguments)
            {
                Control control = new Control()
                {
                    Name = entry.Key.Trim().Replace(" ", "_").Replace("  ", "_"),
                    Type = "text",
                    Title = entry.Key,
                    Ref = $"/Instance/customParameter/{form.Name}/{entry.Key.Trim().Replace(" ", "_").Replace("  ", "_")}",
                    Columnsize = 3,
                };
                lstControl.Add(control);
            }

            form.Group.Displaycolumn.Control = lstControl;
            string xml = this.Serialize<Form>(form);
            if (!string.IsNullOrEmpty(xml))
            {
                xmlDoc.LoadXml(xml);
                string taskName = Regex.Replace(tasks.TaskName, @"\s", string.Empty);
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "LANGCODE", userLogin.objUser.NlsCode },
                { "TASKNAME",  taskName },
            };
                using DbConnection objConn = DbFactory.GetDbConnection(userLogin.ConnectionStrings.ViewDataSource);
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.ConnectionStrings.ViewDataSource, "SELECT COUNT(1) FROM SCHEDULER_TASK_VIEWS WHERE LANGUAGE_CODE = ~LANGCODE~ AND TASK_NAME = ~TASKNAME~", sqlParameters), userLogin.ClientId);

                if (count > 0)
                {
                    sQL = "UPDATE SCHEDULER_TASK_VIEWS SET TASK_XML = ~xml~, LAST_UPDATED = ~lastupdated~  WHERE LANGUAGE_CODE = ~langcode~ AND TASK_NAME = ~taskname~";
                    objCommand.Parameters.Clear();
                    this.AddInputParameter(xmlDoc.InnerXml, objCommand, "xml", "TASK_XML");
                    this.AddInputParameter(Conversion.GetDateTime(DateTime.Now.ToString()), objCommand, "lastupdated", "LAST_UPDATED");
                    this.AddInputParameter(userLogin.objUser.NlsCode, objCommand, "langcode", "LANGUAGE_CODE");
                    this.AddInputParameter(taskName, objCommand, "taskname", "TASK_NAME");
                    objCommand.CommandText = sQL;
                    objCommand.ExecuteNonQuery();
                }
                else
                {
                    sQL = "INSERT INTO SCHEDULER_TASK_VIEWS VALUES( ~langcode~, ~taskname~, ~xml~, ~lastupdated~)";
                    objCommand.Parameters.Clear();
                    this.AddInputParameter(userLogin.objUser.NlsCode, objCommand, "langcode", "LANGUAGE_CODE");
                    this.AddInputParameter(taskName, objCommand, "taskname", "TASK_NAME");
                    this.AddInputParameter(xmlDoc.InnerXml, objCommand, "xml", "TASK_XML");
                    this.AddInputParameter(Conversion.GetDateTime(DateTime.Now.ToString()), objCommand, "lastupdated", "LAST_UPDATED");
                    objCommand.CommandText = sQL;
                    objCommand.ExecuteNonQuery();
                }
            }
        }

        private bool SaveTaskType(int taskTypeId, Tasks tasks, string xmlString, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            bool success;
            string taskName = tasks.TaskName;
            if (tasks.Arguments.Count < 1)
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("addAtleastOneParameter", PageIdentifier, userLogin));
            }

            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource))
            {
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                string sQL = "UPDATE TM_TASK_TYPE SET DISABLE_DETAILED_STATUS = ~status~, NAME = ~name~, DESCRIPTION = ~description~, CONFIG = ~config~, SYSTEM_MODULE_NAME=~modulename~ WHERE TASK_TYPE_ID=" + taskTypeId;
                objCommand.Parameters.Clear();
                if (tasks.CustomTaskType != null && tasks.CustomTaskType.ShortCode.ToUpper() == "EXTRACT")
                {
                    this.AddInputParameter(-1, objCommand, "status", "DISABLE_DETAILED_STATUS");
                }
                else
                {
                    this.AddInputParameter(0, objCommand, "status", "DISABLE_DETAILED_STATUS");
                }

                this.AddInputParameter(taskName, objCommand, "name", "NAME");
                this.AddInputParameter(taskName, objCommand, "description", "DESCRIPTION");
                this.AddInputParameter(xmlString, objCommand, "config", "CONFIG");
                this.AddInputParameter(CUSTOMTASK, objCommand, "modulename", "SYSTEM_MODULE_NAME");
                objCommand.CommandText = sQL;
                objCommand.ExecuteNonQuery();
                this.CreateXML(tasks, userLogin);
                success = true;
            }

            return success;
        }

        private string Serialize<T>(T dataToSerialize)
        {
            var stringwriter = new System.IO.StringWriter();
            var serializer = new XmlSerializer(typeof(T));
            serializer.Serialize(stringwriter, dataToSerialize);
            return stringwriter.ToString();
        }

        private string GetTaskXmlByDictionary(Tasks tasks)
        {
            Dictionary<string, string> inputDict = tasks.Arguments;
            XElement outElm = new XElement("Task");
            outElm.SetAttributeValue("Name", tasks.TaskName.Replace(" ", string.Empty).Trim());
            if (tasks.CustomTaskType == null)
            {
                outElm.SetAttributeValue("CustomTaskType", string.Empty);
            }
            else
            {
                outElm.SetAttributeValue("CustomTaskType", tasks.CustomTaskType.ShortCode.ToUpper());
            }

            Dictionary<string, string>.KeyCollection keys = inputDict.Keys;
            XElement argsInner = new XElement("Args");

            foreach (string key in keys)
            {
                XElement inner = new XElement("arg");
                inner.Add(new XAttribute("key", key.Trim()));
                inner.Add(new XAttribute("value", string.Empty));
                argsInner.Add(inner);
            }

            outElm.Add(argsInner);
            return outElm.ToString();
        }

        private bool IsDuplicateCustomTask(string taskName, string connectionString)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "tasktypename", taskName },
            };
            string sql = "Select NAME FROM TM_TASK_TYPE WHERE NAME =~tasktypename~";
            using DbReader reader = DbFactory.ExecuteReader(connectionString, sql, dictParams);
            bool success = reader.Read();
            return success;
        }
    }
}
