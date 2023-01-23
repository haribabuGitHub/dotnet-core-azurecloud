// <copyright file="CustomImportHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// CustomImport Helper.
    /// </summary>
    public class CustomImportHelper : ICustomImport
    {
        /// <summary>
        /// SaveCustomImport.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="customImport">customImport.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>true false.</returns>
        public bool SaveCustomImport(int scheduleId, CustomImport customImport, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != customImport.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            ImportExtractOptions objTMModel = new ImportExtractOptions()
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(customImport.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(customImport),
                OptionSetName = customImport.OptionSetName,
                OptionSetId = customImport.TaskManager.OptionSetId,
                TaskTypeId = customImport.TaskManager.TaskType,
                ModuleName = TMConstants.CustomImport,
                ConfigUserId = 0,
                ConfigName = TMConstants.CustomImport,
            };
            objTMModel.ImportToolsOptionset = this.CustomImportOptionSet(customImport);
            importExtract.ProcessRequest(objTMModel, customImport.TaskManager.CronExpression, customImport.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// Get customImport Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of customImport class.</returns>
        public CustomImport GetCustomImportData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            CustomImport customImport = new CustomImport();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.CustomImport, subTaskType, userLogin.objRiskmasterDatabase.DataSourceId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    customImport = JsonConvert.DeserializeObject<CustomImport>(optionSet.ConfigJson);
                    customImport.OptionSetName = optionSet.OptionSetName;
                    customImport.TaskManager.SubTaskType = optionSet.SubTaskNameId;
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserializatio, means the saved config is not valid as of now
                }
            }

            this.BindImportData(customImport, userLogin, customImport.TaskManager.OptionSetId);
            return customImport;
        }

        /// <summary>
        /// Get Bind Import Data.
        /// </summary>
        /// <param name="objRequest">objRequest.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="optionsetId">optionsetId.</param>
        public void BindImportData(CustomImport objRequest, UserLogin userlogin, int optionsetId)
        {
            List<string> tasktypeSCodes = new List<string>();
            tasktypeSCodes.Add("CUSTOM IMPORT");

            // sbose34 changes for RMA-99904-start
            ConfigurationBuilder oConfigurationBuilder;
            IConfiguration m_oConfig;
            List<SubTaskType> fileFormatSCodes = new List<SubTaskType>();
            List<SubTaskType> importTypeSCode = new List<SubTaskType>();
            oConfigurationBuilder = new ConfigurationBuilder();
            oConfigurationBuilder.AddJsonFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources", "fieldsmapping.json"), false, true);
            m_oConfig = oConfigurationBuilder.Build();
            var fileformat_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection("CUSTOM IMPORT").GetChildren();
            foreach (var item in fileformat_section.Select(data => data.Key))
            {
                SubTaskType objItem = new SubTaskType
                {
                    Value = item,
                    Label = item,
                };
                fileFormatSCodes.Add(objItem);
            }

            foreach (var data in fileFormatSCodes)
            {
                var importtype_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection("CUSTOM IMPORT").GetSection(data.Value).GetChildren();
                foreach (var item in importtype_section.Select(data => data.Key))
                {
                    SubTaskType objItem = new SubTaskType
                    {
                        Value = item,
                        Label = item,
                    };
                    importTypeSCode.Add(objItem);
                }
            }

            ImportExtractHelper objHelper = new ImportExtractHelper(userlogin);
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);

            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.FileFormatList = fileFormatSCodes;
            objRequest.ImportTypeList = importTypeSCode;

            if (objRequest.ImportTaskTypeList.Count == 1)
            {
                objRequest.ImportTaskType = objRequest.ImportTaskTypeList[0].Label;
            }

            if (objRequest.FileFormatList.Count == 1)
            {
                objRequest.FileFormatA = objRequest.FileFormatList[0].Label;
            }

            if (objRequest.ImportTypeList.Count == 1)
            {
                objRequest.ImportTypeA = objRequest.ImportTypeList[0].Label;
            }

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

        /// <summary>
        /// Get CustomImport json option set model.
        /// </summary>
        /// <param name="customImport">customImport.</param>
        /// <returns>string.</returns>
        public string GetCustomImportJson(CustomImport customImport)
        {
            return JsonConvert.SerializeObject(customImport);
        }

        private ImportToolsOptionset CustomImportOptionSet(CustomImport customImport)
        {
            ImportToolsOptionset optionSet = new ImportToolsOptionset
            {
                MainTab = new ImportToolsMainTab(),
                GlobalTab = new ImportToolsGlobalTab(),
                PaymentTab = new ImportToolsPaymentTab(),
            };
            optionSet.GlobalTab.FileName = customImport.FileName;
            optionSet.MainTab.ImportTaskType = new Codes { ShortCode = customImport.ImportTaskType, CodeTable = "IMPORT_TASK_TYPE" };
            optionSet.MainTab.FileFormat = new Codes { ShortCode = customImport.FileFormatA, CodeTable = "IMPORT_TOOL_FILE_FORMAT" };
            optionSet.MainTab.ImportType = new Codes { ShortCode = customImport.ImportTypeA, CodeTable = "IMPORT_TYPE" };
            optionSet.MainTab.MigrationImport = false;
            optionSet.MainTab.Mode = customImport.ModeTypeA.ShortCode;
            optionSet.MainTab.OptionsetName = customImport.OptionSetName;
            return optionSet;
        }
    }
}
