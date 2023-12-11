// <copyright file="IHRInterface.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;
    public interface IHRInterface
    {
        /// <summary>
        /// Saves HR Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="hr">HR_INTERFACE model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveHr(int scheduleId, HRInterface hr, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get HR_INTERFACE Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>object of HR_INTERFACE class.</returns>
        public HRInterface GetHrData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}