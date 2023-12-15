// <copyright file="PusHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Dynamic;
    using System.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// PositivePayHelper.
    /// </summary>
    public class PusHelper : IPus
    {
        /// <summary>
        /// Get PUS Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of PUS class.</returns>
        public Pus GetPUSData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            Pus pus = new Pus();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.PUSConst, TMConstants.SubTaskImport, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    pus = JsonConvert.DeserializeObject<Pus>(optionSet.ConfigJson);
                    pus.OptionSetName = optionSet.OptionSetName;
                    pus.TaskManager.SubTaskType = TMConstants.SubTaskImport;
                }
                catch (Exception)
                {
                    if (optionsetId >= 0)
                    {
                        throw;
                    }
                    else
                    {
                        pus = new Pus();
                    }

                    // else do nothing as we are just trying to populate the object from saved config. if it fails deserialization, means the saved config is not valid as of now
                }
            }

            BindImportData(pus, userLogin);

            if (optionSet != null)
            {
                pus.TaskManager.SubTaskType = TMConstants.SubTaskImport;
                DASupplementalsInfoRequest suppReq = new DASupplementalsInfoRequest();
                suppReq.ConfigId = optionSet.ConfigId;
                suppReq.TaskTypeId = optionSet.TaskTypeId;
                suppReq.SubTaskId = optionSet.SubTaskTypeId;
                suppReq.TaskTypeText = TMConstants.PUSConst;
                suppReq.FileFormat = "CSV";
                suppReq.ImportType = "Payment";
                suppReq.UserLogin = userLogin;
                suppReq.OptionsetId = optionsetId;
                pus.DynamicSupplementals = helper.GetSupplementalInfo(suppReq);
            }

            return pus;
        }

        /// <summary>
        /// Saves PUS Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="pus">PUS model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SavePUS(int scheduleId, Pus pus, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != pus.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            ValidateDynamicSupplementals(pus, userLogin);
            pus.TaskManager.SystemModuleName = TMConstants.PUSConst;
            ImportExtractHelper importExtract = new (userLogin);
            pus.TaskManager.SubTaskId = importExtract.GetSubTaskId(pus.TaskManager.TaskType, TMConstants.SubTaskImport, out string subTaskName);
            pus.TaskManager.SubTaskType = TMConstants.SubTaskImport;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(pus.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(pus),
                OptionSetName = pus.OptionSetName,
                OptionSetId = pus.TaskManager.OptionSetId,
                TaskTypeId = pus.TaskManager.TaskType,
                SubTaskTypeId = pus.TaskManager.SubTaskId,
                SubTaskNameId = pus.TaskManager.SubTaskType,
                ModuleName = TMConstants.PUSConst,
                SubModule = pus.ImportType.ToUpper(),
                ConfigName = TMConstants.PUSTaskNameConst,
                ImportToolsOptionset = PUSImportOptionSet(pus, userLogin),
            };
            objTMModel.DynamicSupplementals = pus.DynamicSupplementals;
            importExtract.ProcessRequest(objTMModel, pus.TaskManager.CronExpression, pus.TaskManager.CronType, configKeys);
            return false;
        }

        private static void ValidateDynamicSupplementals(Pus pus, UserLogin userLogin)
        {
            List<ImportTools.Models.MappingConfigField> duplicateObj = new List<ImportTools.Models.MappingConfigField>();
            List<string> duplicateFields = new List<string>();
            try
            {
                pus.DynamicSupplementals?.SupplementalsInfo.ForEach(suppInfo =>
                {
                    var mappedQuery = suppInfo.SuppMapping.Where(x => x.MapFlag && x.DynamicSupplemental);
                    if (mappedQuery != null)
                    {
                        List<ImportTools.Models.MappingConfigField> mappedFields = mappedQuery.ToList();
                        duplicateFields = mappedFields.GroupBy(x => x.Fieldlink).Where(g => g.Count() > 1).Select(group => group.Key).ToList();
                        duplicateObj = mappedFields.Where(p => duplicateFields.Contains(p.Fieldlink)).ToList();
                    }
                });
                if (duplicateObj.Count > 0)
                {
                    string concatenatedFields = string.Join(", ", duplicateFields.Select(p => p));
                    string concatenatedFieldNames = string.Join(", ", duplicateObj.Select(p => p.SourceFieldName));
                    if (duplicateFields.Count == 1)
                    {
                        throw new RMAppException(string.Format(Globalization.GetString("singleDuplicateFieldValidation", userLogin.ClientId), concatenatedFields, concatenatedFieldNames));
                    }
                    else
                    {
                        throw new RMAppException(string.Format(Globalization.GetString("multipleDuplicateFieldValidation", userLogin.ClientId), concatenatedFields, concatenatedFieldNames));
                    }
                }
            }
            catch (Exception exception)
            {
                dynamic exceptionInfo = new ExpandoObject();
                var st = new StackTrace(exception, true);
                var frame = st.GetFrame(0);
                string message = exception.Message;
                exceptionInfo.ClassName = frame.GetMethod().DeclaringType.FullName;
                exceptionInfo.MethodName = frame.GetMethod().Name;
                exceptionInfo.LineNumber = frame.GetFileLineNumber();
                exceptionInfo.StackTrace = exception.StackTrace;
                throw new RMAppException("Error having ClassName:-" + exceptionInfo.ClassName + " Method Name:-" + exceptionInfo.MethodName + " Line Number :-" + exceptionInfo.LineNumber + " Stacktrace" + exceptionInfo.StackTrace);
            }
        }

        private static string PUSImportOptionSet(Pus pus, UserLogin userLogin)
        {
            pus.FileFormat.ShortCode = "CSV";
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            string optionSet = helper.PrepareImportOptionSetConfigJson(pus);
            return optionSet;
        }

        private static void BindImportData(Pus objRequest, UserLogin userLogin)
        {
            List<string> importTypeSCodes = new List<string>();
            List<string> tasktypeSCodes = new List<string>();
            tasktypeSCodes.Add("PUS");
            importTypeSCodes.Add("Payment");
            importTypeSCodes.Add("PaymentDetails");

            ImportExtractHelper objHelper = new (userLogin);
            LocalCache objCache = new (userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userLogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);
            objRequest.ImportTaskType = "PUS";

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
