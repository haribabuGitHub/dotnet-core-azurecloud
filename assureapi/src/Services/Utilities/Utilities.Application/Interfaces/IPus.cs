// <copyright file="IPus.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;
    public interface IPus
    {
        /// <summary>
        /// Saves PUS Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="pus">PUS model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SavePUS(int scheduleId, Pus pus, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get PUS Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>object of PUS class.</returns>
        public Pus GetPUSData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
