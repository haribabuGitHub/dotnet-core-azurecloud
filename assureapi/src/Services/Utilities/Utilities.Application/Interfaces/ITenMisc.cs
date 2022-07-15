// <copyright file="ITenMisc.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TenMisc Interface.
    /// </summary>
    public interface ITenMisc
    {
        /// <summary>
        /// Get1099Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>RM1099.</returns>
        public RM1099 Get1099Data(int optionsetId, UserLogin userLogin, string subTaskType, string configName);

        /// <summary>
        /// SaveMiscData.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="rM1099">rM1099.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>bool.</returns>
        public bool SaveMiscData(int scheduleId, RM1099 rM1099, UserLogin userLogin, IConfiguration configKeys);
    }
}
