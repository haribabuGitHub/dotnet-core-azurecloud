// <copyright file="IvansHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// IvansHelper.
    /// </summary>
    public class IvansHelper : IIvans
    {
        /// <summary>
        /// Saves Ivans Job.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="ivans">ivans.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>false.</returns>
        /// <exception cref="RMAppException">exception.</exception>
        public bool SaveIvans(int scheduleId, Ivans ivans, UserLogin userLogin)
        {
            if (scheduleId != ivans.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            ivans.TaskManager.SystemModuleName = TMConstants.IvansConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            ivans.TaskManager.SubTaskId = importExtract.GetSubTaskId(ivans.TaskManager.TaskType, ivans.TaskManager.SubTaskType, out string subTaskName);
            ivans.TaskManager.SubTaskLabel = subTaskName;
            ivans.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(ivans.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(ivans),
                OptionSetName = ivans.OptionSetName,
                OptionSetId = ivans.TaskManager.OptionSetId,
                TaskTypeId = ivans.TaskManager.TaskType,
                SubTaskTypeId = ivans.TaskManager.SubTaskId,
                SubTaskNameId = ivans.TaskManager.SubTaskType,
                ModuleName = TMConstants.IvansConst,
                ConfigUserId = 0,
                ConfigName = TMConstants.IvansConst,
            };

            importExtract.ProcessRequest(objTMModel, ivans.TaskManager.CronExpression, ivans.TaskManager.CronType, userLogin.Configuration);
            return false;
        }

        /// <summary>
        /// Get Ivans Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>ivans</returns>
        public Ivans GetIvansData(int optionsetId, UserLogin userLogin)
        {
            Ivans ivans = new Ivans();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.IvansConst, string.Empty, userLogin.objRiskmasterDatabase.DataSourceId, string.Empty);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    ivans = JsonConvert.DeserializeObject<Ivans>(optionSet.ConfigJson);
                    ivans.OptionSetName = optionSet.OptionSetName;
                    ivans.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId > 0)
                    {
                        throw;
                    }
                    else
                    {
                        ivans = new Ivans();
                    }
                }
            }

            return ivans;
        }
    }
}
