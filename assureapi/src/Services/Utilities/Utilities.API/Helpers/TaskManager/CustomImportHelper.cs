// <copyright file="CustomImportHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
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
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(customImport.TaskManager, userLogin),
                OptionSetJson = this.GetCustomImportJson(customImport),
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
            string json = helper.GetOptionsetConfigJson(optionsetId, TMConstants.CustomImport, subTaskType, out string optionSetName, configName);
            if (!string.IsNullOrEmpty(json))
            {
                customImport = JsonConvert.DeserializeObject<CustomImport>(json);
                customImport.OptionSetName = optionSetName;
            }

            this.BindImportData(customImport, userLogin, customImport.TaskManager.OptionSetId);
            return customImport;
        }

        /// <summary>
        /// BindExportTypeListData.
        /// </summary>
        /// <returns>lstBindList.</returns>
        public List<TaskType> BindImportTypeListData()
        {
            List<TaskType> lstBindList = new List<TaskType>();
            TaskType objBindList = new TaskType() { Label = "Claim", Value = 0 };
            lstBindList.Add(objBindList);
            objBindList = new TaskType() { Label = "Entity", Value = 1 };
            lstBindList.Add(objBindList);

            return lstBindList;
        }

        /// <summary>
        /// AppendMedicalReserveByList.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="val">val.</param>
        /// <returns>return list of transaction type.</returns>
        public List<SubTaskType> AppendMedicalReserveByList(string connectionString, string val)
        {
            List<SubTaskType> lstItem = new List<SubTaskType>();

            string sql = "SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC "
                        + " FROM CODES, CODES_TEXT , CODES CODES1, GLOSSARY "
                        + " WHERE CODES_TEXT.CODE_ID = CODES.CODE_ID AND CODES.RELATED_CODE_ID = CODES1.CODE_ID "
                        + "AND UPPER(SYSTEM_TABLE_NAME) = 'RESERVE_TYPE' AND CODES.DELETED_FLAG <> -1 AND CODES1.TABLE_ID = GLOSSARY.TABLE_ID ";
            if (val == "M")
            {
                sql += "AND UPPER(CODES1.SHORT_CODE) = 'M'";
            }
            else
            {
                sql += "AND UPPER(CODES1.SHORT_CODE) != 'M'";
            }

            sql += "  ORDER BY CODES.SHORT_CODE";
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    SubTaskType objItem = new SubTaskType
                    {
                        Value = objReader.GetString("SHORT_CODE"),
                        Label = objReader.GetString("CODE_DESC"),
                    };
                    lstItem.Add(objItem);
                }
            }

            return lstItem;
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
            List<string> fileFormatSCodes = new List<string>();
            List<string> importTypeSCodes = new List<string>();
            tasktypeSCodes.Add("CUSTOM IMPORT");
            fileFormatSCodes.Add("XML");
            importTypeSCodes.Add("CLAIMSGC");

            ImportExtractHelper objHelper = new ImportExtractHelper(userlogin);
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);

            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.FileFormatList = objHelper.GetCodeListData("IMPORT_TOOL_FILE_FORMAT", userlogin.objRiskmasterDatabase.ConnectionString, fileFormatSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);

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
