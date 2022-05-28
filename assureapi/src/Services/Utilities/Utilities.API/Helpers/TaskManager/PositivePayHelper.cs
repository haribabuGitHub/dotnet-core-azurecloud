// <copyright file="PositivePayHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System.Collections.Generic;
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

            ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
            ppy.TaskManager.SubTaskId = importExtract.GetSubTaskId(ppy.TaskManager.TaskType, ppy.TaskManager.SubTaskType, out string subTaskName);
            ppy.TaskManager.SubTaskLabel = subTaskName;
            ppy.TaskManager.SubTaskName = subTaskName;
            ImportExtractOptions objTMModel = new ImportExtractOptions
            {
                TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(ppy.TaskManager, userLogin),
                OptionSetJson = this.GetPPYJson(ppy),
                OptionSetName = ppy.OptionSetName,
                OptionSetId = ppy.TaskManager.OptionSetId,
                TaskTypeId = ppy.TaskManager.TaskType,
                SubTaskTypeId = ppy.TaskManager.SubTaskId,
                SubTaskNameId = ppy.TaskManager.SubTaskType,
                ModuleName = TMConstants.PPYConst,
            };

            if (ppy.TaskManager.SubTaskType.ToUpper() == TMConstants.SubTaskExtract)
            {
                objTMModel.SubModule = ppy.Bankformat.ShortCode.ToUpper();
                objTMModel.ConfigName = TMConstants.PPYConst;
                objTMModel.ExtractToolOptionSet = this.PPYExtractOptionSet(ppy, userLogin);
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
            string json = helper.GetOptionsetConfigJson(optionsetId, TMConstants.PPYConst, subTaskType, out string optionSetName, configName);
            if (!string.IsNullOrEmpty(json))
            {
                ppy = JsonConvert.DeserializeObject<PositivePay>(json);
                ppy.OptionSetName = optionSetName;
            }

            return ppy;
        }

        /// <summary>
        /// Get mbr json option set model.
        /// </summary>
        /// <param name="ppy">ppy.</param>
        /// <returns>string.</returns>
        public string GetPPYJson(PositivePay ppy)
        {
            return JsonConvert.SerializeObject(ppy);
        }

        private ExtractToolsOptionset PPYExtractOptionSet(PositivePay ppy, UserLogin objUser)
        {
            ExtractToolsOptionset optionSet = new ExtractToolsOptionset();
            this.SetOptionSet(ppy, optionSet, objUser);
            return optionSet;
        }

        private void SetOptionSet(PositivePay ppy, ExtractToolsOptionset optionSet, UserLogin objUser)
        {
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            FilterCriteria filterCriteria = new FilterCriteria();
            Dictionary<string, object> dictParams;
            List<Codes> lstBankformat = new List<Codes>
            {
                ppy.Bankformat,
            };
            List<Codes> lstBankaccountA = new List<Codes>
            {
                ppy.BankaccountA,
            };
            List<Codes> lstFileformat = new List<Codes>
            {
                ppy.Fileformat,
            };

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", "CODE_LOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "PPYBank_Format", lstBankformat));
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", "CODE_LOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ACCOUNT", lstBankaccountA));
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", "CODE_LOOKUP", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "PPYFile_Format", lstFileformat));
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", "MULTILOOKUP_CODE", string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ACCOUNT", ppy.BankaccountB));
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|DATE_OF_CHECK", "BETWEEN", "Payment Search->Funds->Funds->Check Date", "DATE", ppy.Datefrom, ppy.Dateto);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("FileName", ppy.Filename));

            if (ppy.Bankformat.ShortCode.ToUpper() == "BNYCOMP")
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("CompanyName", ppy.Companyname));
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Destination", ppy.Destinationreceving.ShortCode));
            }
            else if (ppy.Bankformat.ShortCode.ToUpper() == "BNYDET")
            {
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("CompanyName", false, "Option set company name"));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("Destination", false, "Option set destination"));
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("CompanyName", ppy.Companyname));
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Destination", ppy.Destinationreceving.ShortCode));
            }

            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS|VOID_DATE", false, "Payment Search->Funds->Funds->Void/Clear Date"));

            optionSet.filterCriteria.Add(filterCriteria);
        }
    }
}
