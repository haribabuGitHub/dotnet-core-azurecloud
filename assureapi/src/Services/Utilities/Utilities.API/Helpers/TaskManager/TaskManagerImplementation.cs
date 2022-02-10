// <copyright file="TaskManagerImplementation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TaskManager Implementation class.
    /// </summary>
    public class TaskManagerImplementation : ITaskManager
    {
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
    }
}
