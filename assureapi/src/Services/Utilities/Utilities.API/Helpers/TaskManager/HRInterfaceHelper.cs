// <copyright file="HRInterfaceHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// HRINTERFACEHelper.
    /// </summary>
    public class HRInterfaceHelper : IHRInterface
    {
        /// <summary>
        /// Get HR Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of HR_INTERFACE class.</returns>
        public HRInterface GetHrData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            HRInterface hr = new HRInterface();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.HRConst, subTaskType, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    hr = JsonConvert.DeserializeObject<HRInterface>(optionSet.ConfigJson);
                    hr.OptionSetName = optionSet.OptionSetName;
                    hr.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }
                    else
                    {
                        hr = new HRInterface();
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserialization, means the saved config is not valid as of now
                }
            }

            if (string.IsNullOrEmpty(subTaskType))
            {
                subTaskType = hr.TaskManager.SubTaskType;
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                BindImportData(hr, userLogin);
            }

            return hr;
        }

        /// <summary>
        /// Saves HRInterface Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="hr">HRInterface model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveHr(int scheduleId, HRInterface hr, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != hr.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            hr.TaskManager.SystemModuleName = TMConstants.HRConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            hr.TaskManager.SubTaskId = importExtract.GetSubTaskId(hr.TaskManager.TaskType, hr.TaskManager.SubTaskType, out string subTaskName);
            hr.TaskManager.SubTaskLabel = subTaskName;
            hr.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(hr.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(hr),
                OptionSetName = hr.OptionSetName,
                OptionSetId = hr.TaskManager.OptionSetId,
                TaskTypeId = hr.TaskManager.TaskType,
                SubTaskTypeId = hr.TaskManager.SubTaskId,
                SubTaskNameId = hr.TaskManager.SubTaskType,
                ModuleName = TMConstants.HRConst,
                ConfigName = TMConstants.HRConst,
            };

            if (hr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = HRImportOptionSet(hr, userLogin);
            }

            importExtract.ProcessRequest(objTMModel, hr.TaskManager.CronExpression, hr.TaskManager.CronType, configKeys);
            return false;
        }

        private static string HRImportOptionSet(HRInterface hr, UserLogin userLogin)
        {
            hr.FileFormat.ShortCode = "TEXT";
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(hr);
            return optionSet;
        }

        private static void BindImportData(HRInterface objRequest, UserLogin userLogin)
        {
            List<string> importTypeSCodes = new List<string>();
            List<string> tasktypeSCodes = new List<string>();
            List<string> workDaysPerWeek = new List<string>();
            List<string> empMatchCriteria = new List<string>();
            List<string> supMatchCriteria = new List<string>();

            empMatchCriteria.Add("EmpNumber");
            empMatchCriteria.Add("EmpSSN");
            empMatchCriteria.Add("EmpNumberIfNotThenSSN");
            empMatchCriteria.Add("EmpNumberAndLastName");
            supMatchCriteria.Add("FirstAndLastName");
            supMatchCriteria.Add("FirstAndLastNameSSN");
            supMatchCriteria.Add("FirstAndLastNameEmpNum");
            supMatchCriteria.Add("FirstLastNameEmpNumSSN");

            tasktypeSCodes.Add("HR_INTERFACE");
            importTypeSCodes.Add("EMPLOYEE");

            workDaysPerWeek.Add("5");
            workDaysPerWeek.Add("6");
            workDaysPerWeek.Add("7");
            ImportExtractHelper objHelper = new ImportExtractHelper(userLogin);
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);
            objRequest.ImportTaskType = "HR_INTERFACE";

            objRequest.WorkDaysPerWeekList = objHelper.GetCodeListData("HRINTERFACE_DFLT_WRKDY_PRWK", userLogin.objRiskmasterDatabase.ConnectionString, workDaysPerWeek);
            objRequest.EmployeeMatchCriteriaList = objHelper.GetCodeListData("HRINTERFACE_EMP_CRITERIA", userLogin.objRiskmasterDatabase.ConnectionString, empMatchCriteria);
            objRequest.SupervisorMatchCriteriaList = objHelper.GetCodeListData("HRINTERFACE_SPRVSR_CRITERIA", userLogin.objRiskmasterDatabase.ConnectionString, supMatchCriteria);

            if (objRequest.ModeTypeA.Id == 0)
            {
                string shortCode = string.Empty;
                string codeDesc = string.Empty;
                objRequest.ModeTypeA.Id = objCache.GetShortCodeId("BOTH", "MODE_TYPE");
                objCache.GetCodeInfo(objRequest.ModeTypeA.Id, ref shortCode, ref codeDesc);
                objRequest.ModeTypeA.ShortCode = shortCode;
                objRequest.ModeTypeA.Desc = codeDesc;
            }
        }
    }
}