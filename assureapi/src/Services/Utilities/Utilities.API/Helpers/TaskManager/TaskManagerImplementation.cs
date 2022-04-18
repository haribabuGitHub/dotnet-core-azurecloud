// <copyright file="TaskManagerImplementation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Serialization;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TaskManager Implementation class.
    /// </summary>
    public class TaskManagerImplementation : ITaskManager
    {
        /// <summary>
        /// page Identifier.
        /// </summary>
        private const int PageIdentifier = 650;

        /// <summary>
        /// CUSTOM TASK.
        /// </summary>
        private const string CUSTOMTASK = "custom";

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerImplementation"/> class.
        /// </summary>
        public TaskManagerImplementation()
        {
        }

        /// <summary>
        /// Get Task List.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="filterRecord">filterRecord.</param>
        /// <returns>list of TaskTypeOption.</returns>
        public List<TaskTypeOption> GetTaskList(UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, bool filterRecord = false)
        {
            ArrayList objRemoveJobsList = new ArrayList();
            SysSettings objsettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configJson, connectionStringKeys);
            if (!objsettings.UsePolicyInterface)
            {
                objRemoveJobsList.Add("PolicySystemUpdate");
                objRemoveJobsList.Add("ClaimBalancing");
            }

            if (!objsettings.XybionMBREnable)
            {
                objRemoveJobsList.Add("XybionMBR");
            }

            if (!objsettings.UseDocumentSearch)
            {
                objRemoveJobsList.Add("DocumentSearch");
            }

            objRemoveJobsList.Add("LossCodeMappingImport");
            if (!objsettings.ScheduleExecutiveSummaryInOfflineMode)
            {
                objRemoveJobsList.Add("ExecutiveSummaryScheduler");
            }

            objRemoveJobsList.Add("OSHAReports");
            if (objsettings.UseMultiCurrency == 0)
            {
                objRemoveJobsList.Add("CurrencyExchangeInterface");
            }

            if (!objsettings.RMXAMLEnable)
            {
                objRemoveJobsList.Add("SubproAmali");
            }

            if (!objsettings.RMXVPEnable)
            {
                objRemoveJobsList.Add("Viewpost");
            }

            List<TaskTypeOption> lstTaskType = new List<TaskTypeOption>();
            string sql = filterRecord ? $"SELECT DISTINCT NAME, SYSTEM_MODULE_NAME, TT.TASK_TYPE_ID FROM TM_TASK_TYPE TT INNER JOIN TM_JOBS_HIST TH ON TH.TASK_TYPE_ID = TT.TASK_TYPE_ID WHERE TT.IS_UX_JOB =1 AND TH.IS_UX_JOB =1 AND TM_DSNID={userLogin.objRiskmasterDatabase.DataSourceId}" : "SELECT NAME,SYSTEM_MODULE_NAME,TASK_TYPE_ID FROM TM_TASK_TYPE WHERE IS_UX_JOB = 1";

            using DbReader reader = DbFactory.ExecuteReader(connectionStringKeys.TaskManagerDataSource, sql);
            while (reader.Read())
            {
                if (!filterRecord && objRemoveJobsList.Contains(Conversion.ConvertObjToStr(reader.GetString("SYSTEM_MODULE_NAME"))))
                {
                    continue;
                }

                TaskTypeOption taskType = new TaskTypeOption
                {
                    Label = reader.GetString("NAME"),
                    Value = Conversion.ConvertObjToStr(reader.GetInt32("TASK_TYPE_ID")),
                    SystemModuleName = reader.GetString("SYSTEM_MODULE_NAME"),
                };
                lstTaskType.Add(taskType);
            }

            return lstTaskType;
        }

        /// <summary>
        /// Deletes the schedule.
        /// </summary>
        /// <param name="scheduledjobIds">The scheduledjob identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="tmConnectionString">The tm connection string.</param>
        /// <returns>bool value.</returns>
        public bool DeleteSchedule(string scheduledjobIds, UserLogin userLogin, string tmConnectionString)
        {
            bool success = default;
            string[] scheduleIds = scheduledjobIds.Split(',');
            int scheduledjobId;
            if (scheduleIds.Length > 0)
            {
                TaskManagerHelper objTaskManagerHelper = new TaskManagerHelper();
                using DbConnection dbConnection = DbFactory.GetDbConnection(tmConnectionString);
                dbConnection.Open();
                foreach (string jobId in scheduleIds)
                {
                    scheduledjobId = Conversion.ConvertObjToInt(jobId, userLogin.ClientId);
                    using DbCommand command = dbConnection.CreateCommand();
                    objTaskManagerHelper.DeleteDAStagingDatabaseEntries(scheduledjobId, tmConnectionString);
                    string sSQL = "DELETE FROM TM_SCHEDULE WHERE SCHEDULE_ID = " + scheduledjobId;
                    command.CommandText = sSQL;
                    command.ExecuteNonQuery();
                    success = true;
                }
            }

            return success;
        }

        /// <summary>
        /// Retrieves the job file.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="taskMgrConnectionString">The task MGR connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>object of JobFile.</returns>
        public JobFile RetrieveJobFile(long jobId, string taskMgrConnectionString, int clientId)
        {
            JobFile objJobFile = new JobFile();
            if (jobId > 0)
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                string sql = "SELECT FILE_DATA, FILE_NAME FROM TM_JOBS_DOCUMENT WHERE JOB_ID = ~jobid~";
                dictParams.Add("jobid", jobId);
                using DbReader reader = DbFactory.ExecuteReader(taskMgrConnectionString, sql, dictParams);
                if (reader.Read())
                {
                    objJobFile.JobId = jobId;
                    objJobFile.FileName = reader.GetString("FILE_NAME");
                    objJobFile.FileContents = reader.GetAllBytes("FILE_DATA") != null ? new MemoryStream(reader.GetAllBytes("FILE_DATA")).ToArray() : default;
                    objJobFile.Reportbase64 = Convert.ToBase64String(objJobFile.FileContents);
                    return objJobFile;
                }
                else
                {
                    throw new FileInputOutputException(Globalization.GetString("Settings.RetrieveFile.SourceFileNotExist", clientId));
                }
            }
            else
            {
                return objJobFile;
            }
        }

        /// <summary>
        /// Create Task Type.
        /// </summary>
        /// <param name="tasks">the task.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="hostEnvironment">the hostEnvironment.</param>
        /// <param name="configuration">the configuration.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        public bool CreateTaskType(Tasks tasks, ConnectionStrings connectionStrings, IWebHostEnvironment hostEnvironment, IConfiguration configuration, UserLogin userLogin)
        {
            return this.InsertTaskType(tasks, this.GetTaskXmlByDictionary(tasks), connectionStrings, hostEnvironment, configuration, userLogin);
        }

        /// <summary>
        /// Update Task Type.
        /// </summary>
        /// <param name="tasks">the task.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="hostEnvironment">the hostEnvironment.</param>
        /// <param name="configuration">the configuration.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        public bool UpdateTaskType(Tasks tasks, ConnectionStrings connectionStrings, IWebHostEnvironment hostEnvironment, IConfiguration configuration, UserLogin userLogin)
        {
            return this.SaveTaskType(tasks.TaskId, tasks, this.GetTaskXmlByDictionary(tasks), connectionStrings, hostEnvironment, configuration, userLogin);
        }

        /// <summary>
        /// Get Custom Task List.
        /// </summary>
        /// <param name="connectionString">connectionStringKeys.</param>
        /// <returns>list of Custom Task.</returns>
        public CustomTasks GetCustomTaskList(string connectionString)
        {
            CustomTasks lstTaskType = new CustomTasks();
            List<CustomTasksOption> customTasksOptions = new List<CustomTasksOption>();
            string sql = "SELECT NAME, SYSTEM_MODULE_NAME, DESCRIPTION, TASK_TYPE_ID FROM TM_TASK_TYPE WHERE IS_UX_JOB = 1 AND SYSTEM_MODULE_NAME NOT IN ('DAPageAPIRedirection','BES')";
            using DbReader reader = DbFactory.ExecuteReader(connectionString, sql);
            while (reader.Read())
            {
                CustomTasksOption taskType = new CustomTasksOption
                {
                    TaskTypeId = reader.GetInt32("TASK_TYPE_ID"),
                    Name = reader.GetString("NAME"),
                    Description = reader.GetString("DESCRIPTION"),
                };
                customTasksOptions.Add(taskType);
            }

            CustomTasksList customTasksList = new CustomTasksList
            {
                CustomTasks = customTasksOptions,
            };
            lstTaskType.Embedded = customTasksList;
            return lstTaskType;
        }

        /// <summary>
        /// Get Custom Task Details.
        /// </summary>
        /// <param name="taskId">The task id.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <returns>Custom Task.</returns>
        public bool DeleteCustomTask(int taskId, string connectionString)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "tasktypeid", taskId },
            };
            string sql = "DELETE FROM TM_TASK_TYPE WHERE IS_UX_JOB = 1 AND TASK_TYPE_ID =~tasktypeid~";
            DbFactory.ExecuteNonQuery(connectionString, sql, dictParams);
            return true;
        }

        /// <summary>
        /// Get Emai lOption List.
        /// </summary>
        /// <param name="connectionStrings">The Connection Strings.</param>
        /// <param name="configuration">The Configrations.</param>
        /// <param name="userLogin">The UserLogin.</param>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetEmailOptionList(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            List<TaskType> lstOption = new List<TaskType>
            {
                new TaskType { Label = new TaskManagerHelper().GetMLText("lblTasksExecutedWithError", PageIdentifier, connectionStrings, configuration, userLogin), Value = 0 },
                new TaskType { Label = new TaskManagerHelper().GetMLText("lblAllTasksStatuses", PageIdentifier, connectionStrings, configuration, userLogin), Value = 1 },
            };

            return lstOption;
        }

        private string GetTaskXmlByDictionary(Tasks tasks)
        {
            Dictionary<string, string> inputDict = tasks.Arguments;
            XElement outElm = new XElement("Task");
            outElm.SetAttributeValue("Name", tasks.TaskName.Replace(" ", string.Empty).Trim());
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

        private bool InsertTaskType(Tasks tasks, string xmlString, ConnectionStrings connectionStrings, IWebHostEnvironment hostEnvironment, IConfiguration configuration, UserLogin userLogin)
        {
            string taskName = tasks.TaskName;
            if (this.IsDuplicateCustomTask(taskName, connectionStrings.TaskManagerDataSource))
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("duplicateTaskName", PageIdentifier, connectionStrings, configuration, userLogin));
            }
            else if (tasks.Arguments.Count < 1)
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("addAtleastOneParameter", PageIdentifier, connectionStrings, configuration, userLogin));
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
                this.AddInputParameter(0, objCommand, "status", "DISABLE_DETAILED_STATUS");
                this.AddInputParameter(CUSTOMTASK, objCommand, "modulename", "SYSTEM_MODULE_NAME");
                objCommand.CommandText = sQL;
                objCommand.ExecuteNonQuery();
                this.CreateXML(tasks, hostEnvironment);
                success = true;
            }

            return success;
        }

        private bool SaveTaskType(int taskTypeId, Tasks tasks, string xmlString, ConnectionStrings connectionStrings, IWebHostEnvironment hostEnvironment, IConfiguration configuration, UserLogin userLogin)
        {
            bool success;
            string taskName = tasks.TaskName;
            if (tasks.Arguments.Count < 1)
            {
                throw new RMAppException(new TaskManagerHelper().GetMLText("addAtleastOneParameter", PageIdentifier, connectionStrings, configuration, userLogin));
            }

            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource))
            {
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                string sQL = "UPDATE TM_TASK_TYPE SET DISABLE_DETAILED_STATUS = ~status~, NAME = ~name~, DESCRIPTION = ~description~, CONFIG = ~config~, SYSTEM_MODULE_NAME=~modulename~ WHERE TASK_TYPE_ID=" + taskTypeId;
                objCommand.Parameters.Clear();
                this.AddInputParameter(0, objCommand, "status", "DISABLE_DETAILED_STATUS");
                this.AddInputParameter(taskName, objCommand, "name", "NAME");
                this.AddInputParameter(taskName, objCommand, "description", "DESCRIPTION");
                this.AddInputParameter(xmlString, objCommand, "config", "CONFIG");
                this.AddInputParameter(CUSTOMTASK, objCommand, "modulename", "SYSTEM_MODULE_NAME");
                objCommand.CommandText = sQL;
                objCommand.ExecuteNonQuery();
                this.CreateXML(tasks, hostEnvironment);
                success = true;
            }

            return success;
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

        private void CreateXML(Tasks tasks, IWebHostEnvironment hostEnvironment)
        {
            XmlDocument xmlDoc = new XmlDocument();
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
                string fileName = $"{tasks.TaskName.Trim().Replace(" ", string.Empty).Replace("  ", string.Empty).ToLower()}.xml";
                xmlDoc.LoadXml(xml);
                Directory.CreateDirectory(Path.Combine(hostEnvironment.ContentRootPath, Path.Combine("App_Data", "customxml")));
                xmlDoc.Save(Path.Combine(hostEnvironment.ContentRootPath, Path.Combine("App_Data", "customxml", fileName)));
            }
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

        private string Serialize<T>(T dataToSerialize)
        {
            var stringwriter = new System.IO.StringWriter();
            var serializer = new XmlSerializer(typeof(T));
            serializer.Serialize(stringwriter, dataToSerialize);
            return stringwriter.ToString();
        }
    }
}
