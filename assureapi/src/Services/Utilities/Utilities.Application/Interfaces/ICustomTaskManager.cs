// <copyright file="ICustomTaskManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application
{
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Custom Taskmanager Interface.
    /// </summary>
    public interface ICustomTaskManager
    {
        /// <summary>
        /// Create TaskType.
        /// </summary>
        /// <param name="tasks"></param>
        /// <param name="connectionStrings"></param>
        /// <param name="userLogin"></param>
        /// <returns></returns>
        public bool CreateTaskType(Tasks tasks, ConnectionStrings connectionStrings, UserLogin userLogin);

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
        /// Update TaskType.
        /// </summary>
        /// <param name="tasks"></param>
        /// <param name="connectionStrings"></param>
        /// <param name="hostEnvironment"></param>
        /// <param name="configuration"></param>
        /// <param name="userLogin"></param>
        /// <returns></returns>
        public bool UpdateTaskType(Tasks tasks, ConnectionStrings connectionStrings, UserLogin userLogin);
    }
}