// <copyright file="IEdiUS.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;
    public interface IEdiUS
    {
        /// <summary>
        /// Saves EDI US Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="EdiUS">EDI US model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveEdiUS(int scheduleId, EdiUS EdiUS, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get EDI US Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>object of EDI US class.</returns>
        public EdiUS GetEdiUSData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
