// <copyright file="MBRHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Mbr Helper Class.
    /// </summary>
    public class MbrHelper : IMbr
    {
        /// <summary>
        /// Saves MBR Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="mbr">MBR model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMBR(int scheduleId, Mbr mbr, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != mbr.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            mbr.TaskManager.SystemModuleName = TMConstants.MBRConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            mbr.TaskManager.SubTaskId = importExtract.GetSubTaskId(mbr.TaskManager.TaskType, mbr.TaskManager.SubTaskType, out string subTaskName);
            mbr.TaskManager.SubTaskLabel = subTaskName;
            mbr.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(mbr.TaskManager, userLogin),
                OptionSetJson = this.GetMBRJson(mbr),
                OptionSetName = mbr.OptionSetName,
                OptionSetId = mbr.TaskManager.OptionSetId,
                TaskTypeId = mbr.TaskManager.TaskType,
                SubTaskTypeId = mbr.TaskManager.SubTaskId,
                SubTaskNameId = mbr.TaskManager.SubTaskType,
                ModuleName = TMConstants.MBRConst,
                ConfigUserId = 0,
                ConfigName = TMConstants.MBRConst,
            };

            if (mbr.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                objTMModel.SubModule = mbr.ExportTypeA.Desc.ToUpper();
                objTMModel.ExtractToolOptionSet = this.MBRExtractOptionSet(mbr);
            }

            importExtract.ProcessRequest(objTMModel, mbr.TaskManager.CronExpression, mbr.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// Get MBR Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of MBR class.</returns>
        public Mbr GetMBRData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            Mbr mbr = new Mbr();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string json = helper.GetOptionsetConfigJson(optionsetId, TMConstants.MBRConst, subTaskType, out string optionSetName, configName);

            if (!string.IsNullOrEmpty(json))
            {
                mbr = JsonConvert.DeserializeObject<Mbr>(json);
                mbr.OptionSetName = optionSetName;
            }

            return mbr;
        }

        /// <summary>
        /// BindExportTypeListData.
        /// </summary>
        /// <returns>lstBindList.</returns>
        public List<TaskType> BindExportTypeListData()
        {
            List<TaskType> lstBindList = new List<TaskType>();
            TaskType objBindList = new TaskType() { Label = "Claim", Value = 0 };
            lstBindList.Add(objBindList);
            objBindList = new TaskType() { Label = "Entity", Value = 1 };
            lstBindList.Add(objBindList);

            return lstBindList;
        }

        /// <summary>
        /// Get mbr json option set model.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <returns>string.</returns>
        public string GetMBRJson(Mbr mbr)
        {
            return JsonConvert.SerializeObject(mbr);
        }

        private ExtractToolsOptionset MBRExtractOptionSet(Mbr mbr)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            this.SetOptionSetForClaim(mbr, optionSet);
            return optionSet;
        }

        private void SetOptionSetForClaim(Mbr mbr, ExtractToolsOptionset optionSet)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            filterCriteria.SearchFields.Add(this.AddOptionsetField("d10d87e2add259a2290fccb106d8c454a28e53b57f688f73e37a858ee6e9423c", ">=", string.Empty, string.Empty, mbr.ExportDateOnUIForEntity, "Claim Search->Claim->Claim Info->Claim Last Updated Date"));
            optionSet.filterCriteria.Add(filterCriteria);
        }

        private OptionsetField AddOptionsetField(string fieldLink, string operation, string codeId, string codeTable, string startDate, string fieldDescription)
        {
            OptionsetField objOptionsetField = new OptionsetField
            {
                FieldLink = fieldLink,
                Operation = operation,
                StartDate = startDate,
                CodeTable = codeTable,
                FieldDescription = fieldDescription,
            };

            if (codeId.Contains(","))
            {
                objOptionsetField.CodeList = codeId;
            }
            else
            {
                objOptionsetField.CodeId = codeId;
            }

            return objOptionsetField;
        }
    }
}
