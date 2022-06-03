using System;
using System.Collections.Generic;
using System.Text;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Utilities.Application.Models.TaskManager;

namespace Utilities.Application.Interfaces
{
    public interface ICustomImport
    {
        /// <summary>
        /// Save PPY Data
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="ppy">ppy.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>returns true or false.</returns>
        public bool SaveCustomImport(int scheduleId, CustomImport customImport, UserLogin userLogin, IConfiguration configKeys);


        /// <summary>
        /// GetPPYData.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>return PPY object.</returns>
        public CustomImport GetCustomImportData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
