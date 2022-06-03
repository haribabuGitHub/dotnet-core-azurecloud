// <copyright file="IBusinessAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface ICustomImport
    {
        /// <summary>
        /// SaveCustomImport.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="customImport">customImport.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>true false</returns>
        public bool SaveCustomImport(int scheduleId, CustomImport customImport, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// GetCustomImportData.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>CustomImport.</returns>
        public CustomImport GetCustomImportData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
