// <copyright file="PositivePayHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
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
    /// PositivePayHelper.
    /// </summary>
    public class PositivePayHelper : IPositivePay
    {
        /// <summary>
        /// SavePositivePay.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="ppy">ppy model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SavePositivePay(int scheduleId, PositivePay ppy, UserLogin userLogin, IConfiguration configKeys)
        {
            if (scheduleId != ppy.TaskManager.ScheduleId)
            {
                throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
            }

            ppy.TaskManager.SystemModuleName = TMConstants.PPYConst;
            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            ppy.TaskManager.SubTaskId = importExtract.GetSubTaskId(ppy.TaskManager.TaskType, ppy.TaskManager.SubTaskType, out string subTaskName);
            ppy.TaskManager.SubTaskLabel = subTaskName;
            ppy.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(ppy.TaskManager, userLogin),
                OptionSetJson = importExtract.PrepareOptionSetConfigJson(ppy),
                OptionSetName = ppy.OptionSetName,
                OptionSetId = ppy.TaskManager.OptionSetId,
                TaskTypeId = ppy.TaskManager.TaskType,
                SubTaskTypeId = ppy.TaskManager.SubTaskId,
                SubTaskNameId = ppy.TaskManager.SubTaskType,
                ModuleName = TMConstants.PPYConst,
                ConfigName = TMConstants.PostitivePayTaskNameConst,
            };

            if (ppy.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                if (ppy.Bankformat.ShortCode.ToUpper() == "BNY")
                {
                    objTMModel.SubModule = ppy.Bankformat.ShortCode.ToUpper() + ppy.Fileformat.ShortCode.ToUpper();
                }
                else
                {
                    objTMModel.SubModule = ppy.Bankformat.ShortCode.ToUpper();
                }

                objTMModel.ConfigName = TMConstants.PostitivePayTaskNameConst;
                objTMModel.ExtractToolOptionSetCollection = this.PPYExtractOptionSet(ppy, userLogin);
            }
            else if (ppy.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                objTMModel.ImportToolsOptionset = this.PPYImportOptionSet(ppy);
            }

            importExtract.ProcessRequest(objTMModel, ppy.TaskManager.CronExpression, ppy.TaskManager.CronType, configKeys);
            return false;
        }

        /// <summary>
        /// GetPositivePayData.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>return PPY object.</returns>
        public PositivePay GetPositivePayData(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            PositivePay ppy = new PositivePay();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.PostitivePayTaskNameConst, subTaskType, userLogin.objRiskmasterDatabase.DataSourceId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    ppy = JsonConvert.DeserializeObject<PositivePay>(optionSet.ConfigJson);
                    ppy.OptionSetName = optionSet.OptionSetName;
                    ppy.TaskManager.SubTaskType = optionSet.SubTaskNameId;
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

            if (string.IsNullOrEmpty(subTaskType))
            {
                subTaskType = ppy.TaskManager.SubTaskType;
            }

            if (subTaskType.ToUpper() == TMConstants.SubTaskImport)
            {
                this.BindImportData(ppy, userLogin);
            }

            return ppy;
        }

        /// <summary>
        /// Get Bind Import Data.
        /// </summary>
        /// <param name="objRequest">objRequest.</param>
        /// <param name="userlogin">userlogin.</param>
        public void BindImportData(PositivePay objRequest, UserLogin userlogin)
        {
            List<string> tasktypeSCodes = new List<string>();
            List<string> importTypeSCodes = new List<string>();
            tasktypeSCodes.Add("PPY");
            importTypeSCodes.Add("CLEARCHECK");

            ImportExtractHelper objHelper = new ImportExtractHelper(userlogin);
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);

            objRequest.ImportTaskTypeList = objHelper.GetCodeListData("IMPORT_TASK_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, tasktypeSCodes);
            objRequest.ImportTypeList = objHelper.GetCodeListData("IMPORT_TYPE", userlogin.objRiskmasterDatabase.ConnectionString, importTypeSCodes);

            if (objRequest.ImportTaskTypeList.Count == 1)
            {
                objRequest.ImportTaskType = objRequest.ImportTaskTypeList[0].Label;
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

        private ImportToolsOptionset PPYImportOptionSet(PositivePay ppy)
        {
            ImportToolsOptionset optionSet = new ImportToolsOptionset
            {
                MainTab = new ImportToolsMainTab(),
                GlobalTab = new ImportToolsGlobalTab(),
                PaymentTab = new ImportToolsPaymentTab(),
            };
            optionSet.GlobalTab.FileName = ppy.Filename;
            optionSet.MainTab.ImportTaskType = new Codes { ShortCode = ppy.ImportTaskType, CodeTable = "IMPORT_TASK_TYPE" };
            optionSet.MainTab.FileFormat = new Codes { ShortCode = ppy.Fileformat.ShortCode, CodeTable = "PPYIMPORT_File_Format" };
            optionSet.MainTab.ImportType = new Codes { ShortCode = ppy.ImportTypeA, CodeTable = "IMPORT_TYPE" };
            optionSet.MainTab.MigrationImport = false;
            optionSet.MainTab.Mode = ppy.ModeTypeA.ShortCode;
            optionSet.MainTab.OptionsetName = ppy.OptionSetName;
            return optionSet;
        }

        private ExtractToolOptionSetCollection PPYExtractOptionSet(PositivePay ppy, UserLogin objUser)
        {
            ExtractToolOptionSetCollection extractToolOptionSetCollection = new ExtractToolOptionSetCollection();
            this.SetOptionSet(ppy, extractToolOptionSetCollection, objUser);
            return extractToolOptionSetCollection;
        }

        private void SetOptionSet(PositivePay ppy, ExtractToolOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            FilterCriteria filterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;
            string bankFormat = ppy.Bankformat.ShortCode.ToUpper();

            // filter criteria 1
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ACCOUNT", ppy.Bankaccount));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|CLEARED_FLAG", "<>", "Payment Search->Funds->Funds->Clear Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|PAYMENT_FLAG", "=", "Payment Search->Funds->Funds->Payment Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|TRANS_NUMBER", "<>", "Payment Search->Funds->Funds->Check Number", TMConstants.BooleanFieldType, "0", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|DATE_OF_CHECK", "BETWEEN", "Payment Search->Funds->Funds->Check Date", TMConstants.DateFieldType, ppy.Datefrom, ppy.Dateto);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|VOID_FLAG", "<>", "Payment Search->Funds->Funds->Void Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|AMOUNT", ">", "Payment Search->Funds->Funds->Check Amount", TMConstants.CurrencyFieldType, "0", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("FileName", ppy.Filename));

            if (bankFormat == "BNY")
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("CompanyName", ppy.Companyname));
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Destination", ppy.Destinationreceving.ShortCode));
            }

            if (bankFormat == "BNY" && ppy.Fileformat.ShortCode.ToUpper() == "DET")
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CompanyName", false, "Option set company name", false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("Destination", false, "Option set destination", false));
            }

            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));

            optionSet.filterCriteria.Add(filterCriteria);
            filterCriteria = new FilterCriteria();

            // filter criteria 2
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ACCOUNT", ppy.Bankaccount));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|CLEARED_FLAG", "<>", "Payment Search->Funds->Funds->Clear Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|PAYMENT_FLAG", "=", "Payment Search->Funds->Funds->Payment Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|TRANS_NUMBER", "<>", "Payment Search->Funds->Funds->Check Number", TMConstants.BooleanFieldType, "0", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|VOID_DATE", "BETWEEN", "Payment Search->Funds->Funds->Void Date", TMConstants.DateFieldType, ppy.Datefrom, ppy.Dateto);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|VOID_FLAG", "=", "Payment Search->Funds->Funds->Void Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|AMOUNT", ">", "Payment Search->Funds->Funds->Check Amount", TMConstants.CurrencyFieldType, "0", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("FileName", ppy.Filename));

            if (bankFormat == "BNY")
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("CompanyName", ppy.Companyname));
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Destination", ppy.Destinationreceving.ShortCode));
            }

            if (bankFormat == "BNY" && ppy.Fileformat.ShortCode.ToUpper() == "DET")
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CompanyName", false, "Option set company name", false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("Destination", false, "Option set destination", false));
            }

            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));

            optionSet.filterCriteria.Add(filterCriteria);
            extractToolOptionSetCollection.OptionSetArray.Add(optionSet);
        }
    }
}
