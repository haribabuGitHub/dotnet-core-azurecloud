// <copyright file="ITaskManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Collections.Generic;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Taskmanager Interface.
    /// </summary>
    public interface ITaskManager
    {
        /// <summary>
        /// Get Task List.
        /// </summary>
        /// <param name="userLogin"></param>
        /// <param name="configJson"></param>
        /// <param name="connectionStringKeys"></param>
        /// <param name="filterRecord"></param>
        /// <returns></returns>
        public List<TaskTypeOption> GetTaskList(UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, bool filterRecord = false);

        /// <summary>
        /// Deletes the schedule.
        /// </summary>
        /// <param name="scheduledjobId">The scheduledjob identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="tmConnectionString">The tm connection string.</param>
        /// <returns></returns>
        public bool DeleteSchedule(string scheduledjobIds, UserLogin userLogin, string tmConnectionString);

        /// <summary>
        /// Run Immediate the scheduled job.
        /// </summary>
        /// <param name="scheduledjobId">The scheduledjob identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="tmConnectionString">The tm connection string.</param>
        /// <returns></returns>
        public bool RunImmediateScheduledJob(int scheduledjobId, int clientId, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Retrieves the job file.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="taskMgrConnectionString">The task MGR connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        public JobFile RetrieveJobFile(long jobId, string taskMgrConnectionString, int clientId);

        /// <summary>
        /// Create TaskType.
        /// </summary>
        /// <param name="tasks"></param>
        /// <param name="connectionStrings"></param>
        /// <param name="hostEnvironment"></param>
        /// <param name="configuration"></param>
        /// <param name="userLogin"></param>
        /// <returns></returns>
        public bool CreateTaskType(Tasks tasks, ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin);

        /// <summary>
        /// Update TaskType.
        /// </summary>
        /// <param name="tasks"></param>
        /// <param name="connectionStrings"></param>
        /// <param name="hostEnvironment"></param>
        /// <param name="configuration"></param>
        /// <param name="userLogin"></param>
        /// <returns></returns>
        public bool UpdateTaskType(Tasks tasks, ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin);

        /// <summary>
        /// Delete CustomTask.
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public bool DeleteCustomTask(int taskId, string connectionString);

        /// <summary>
        /// Get CustomTask List.
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public CustomTasks GetCustomTaskList(string connectionString);

        /// <summary>
        /// Get Emai lOption List.
        /// </summary>
        /// <param name="connectionStrings">The Connection Strings.</param>
        /// <param name="configuration">The Configrations.</param>
        /// <param name="userLogin">The UserLogin.</param>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetEmailOptionList(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin);
    }
}
