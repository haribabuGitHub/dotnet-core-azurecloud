// <copyright file="TenMiscHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TenMiscHelper.
    /// </summary>
    public class TenMiscHelper : ITenMisc
    {
        /// <summary>
        /// Get 1099 Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subTaskType.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of RM1099 class.</returns>
        public RM1099 Get1099Data(int optionsetId, UserLogin userLogin, string subTaskType, string configName)
        {
            RM1099 rM1099 = new RM1099();
            ImportExtractHelper helper = new ImportExtractHelper(userLogin);
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.TenMISC, subTaskType, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    rM1099 = JsonConvert.DeserializeObject<RM1099>(optionSet.ConfigJson);
                    rM1099.OptionSetName = optionSet.OptionSetName;
                }
                catch (Exception)
                {
                    // do nothing as we are just trying to populate the object from saved config. if it fails deserializatio, means the saved config is not valid as of now
                }
            }

            return rM1099;
        }

        /// <summary>
        /// SaveMiscData.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="rM1099">rM1099.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>bool.</returns>
        public bool SaveMiscData(int scheduleId, RM1099 rM1099, UserLogin userLogin, IConfiguration configKeys)
        {
            List<int> entityIDLst = new List<int>();
            string message = string.Empty;
            string bnkaccmessage = string.Empty;
            if (rM1099.PayersToExportA.Count > 0)
            {
                int count = 0;
                foreach (var items in rM1099.PayersToExportA)
                {
                    entityIDLst.Add(items.Id);
                    count++;
                }

                message = this.TaxIDExists(userLogin, entityIDLst);
                if (rM1099.SpecifcBankAcCheckbox && rM1099.BankAccountsA.Count > 0)
                {
                    bnkaccmessage = this.ValidateBankAccountNames(userLogin, rM1099, entityIDLst);
                }
            }

            if (!string.IsNullOrEmpty(message))
            {
                throw new RMAppException(message);
            }

            if (!string.IsNullOrEmpty(bnkaccmessage))
            {
                throw new RMAppException(bnkaccmessage);
            }
            else
            {
                if (scheduleId != rM1099.TaskManager.ScheduleId)
                {
                    throw new RMAppException(Globalization.GetString("TaskUpdate.InvalidScheduleId.Error", userLogin.ClientId));
                }

                rM1099.TaskManager.SystemModuleName = TMConstants.TenMISC;
                ImportExtractHelper importExtract = new ImportExtractHelper(userLogin);
                this.SetDates(rM1099);
                ImportExtractOptions objTMModel = new ImportExtractOptions
                {
                    TaskManagerXml = new MessageTemplateHelper().MessageTemplateForTaskManager(rM1099.TaskManager, userLogin),
                    OptionSetJson = importExtract.PrepareOptionSetConfigJson(rM1099),
                    OptionSetName = rM1099.OptionSetName,
                    OptionSetId = rM1099.TaskManager.OptionSetId,
                    TaskTypeId = rM1099.TaskManager.TaskType,
                    SubTaskTypeId = rM1099.TaskManager.SubTaskId,
                    ModuleName = TMConstants.TenMISC,
                    ConfigName = TMConstants.TenMISC,
                };

                importExtract.ProcessRequest(objTMModel, rM1099.TaskManager.CronExpression, rM1099.TaskManager.CronType, configKeys);
                return false;
            }
        }

        /// <summary>
        /// TaxIDExists.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="entityId">entityId.</param>
        /// <returns>message.</returns>
        public string TaxIDExists(UserLogin userlogin, List<int> entityId)
        {
            string taxId = string.Empty;
            string lastName = string.Empty;
            string taxIdv = string.Empty;
            string data = string.Empty;
            string data2 = string.Empty;
            string message = string.Empty;
            Regex regSSN1 = new Regex(@"^\d{3}-\d{2}-\d{4}$");
            Regex regSSN2 = new Regex(@"^\d{2}-\d{7}$");
            Regex regSSN3 = new Regex(@"^\d{3}-\d{3}-\d{3}$");
            foreach (int item in entityId)
            {
                string sql = " select TAX_ID, LAST_NAME, FIRST_NAME from ENTITY where ENTITY_ID = " + item;
                this.GetTaxIdAndLastName(userlogin, ref taxId, ref lastName, sql);

                bool isTaxMatched = !regSSN1.IsMatch(taxId) && !regSSN2.IsMatch(taxId) && !regSSN3.IsMatch(taxId);
                if (string.IsNullOrEmpty(taxId))
                {
                    data = string.IsNullOrEmpty(data) ? lastName : $"{data} ,{lastName}";
                }
                else if (isTaxMatched)
                {
                    if (!string.IsNullOrEmpty(data2))
                    {
                        taxIdv = $"{taxIdv},{taxId}";
                        data2 = $"{data2} ,{lastName}";
                    }
                    else
                    {
                        taxIdv = taxId;
                        data2 = lastName;
                    }
                }
            }

            if (!string.IsNullOrEmpty(data))
            {
                message = Globalization.GetString("Ten99TaxIDErr1", userlogin.ClientId) + data;
            }

            if (!string.IsNullOrEmpty(data2))
            {
                message = Globalization.GetString("Ten99TaxIDErr2", userlogin.ClientId) + data + " " + Globalization.GetString("Ten99TaxIDErr3", userlogin.ClientId) + taxIdv;
            }

            return message;
        }

        /// <summary>
        /// SetDates.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        private void SetDates(RM1099 rM1099)
        {
            if (!rM1099.DateRange)
            {
                DateTime startDate = default;
                DateTime endDate = default;
                var now = DateTime.Now;
                if (rM1099.MonthlyExtract)
                {
                    startDate = new DateTime(now.Year, now.Month - 1, 1);
                    endDate = startDate.AddMonths(1).AddDays(-1);
                }
                else if (rM1099.WeeklyExtract)
                {
                    startDate = now.AddDays(-(int)now.DayOfWeek - 6);
                    endDate = startDate.AddDays(6).AddSeconds(-1);
                }

                if (!string.IsNullOrEmpty(rM1099.FiscalYear))
                {
                    startDate = new DateTime(Conversion.ConvertStrToInteger(rM1099.FiscalYear), 1, 1);
                    endDate = new DateTime(Conversion.ConvertStrToInteger(rM1099.FiscalYear), 12, 31);
                }

                rM1099.DateFrom = Conversion.ToDbDate(startDate);
                rM1099.DateTo = Conversion.ToDbDate(endDate);
            }
        }

        /// <summary>
        /// GetTaxIdAndLastName.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="taxId">taxId.</param>
        /// <param name="lastName">lastName.</param>
        /// <param name="sql">sql.</param>
        private void GetTaxIdAndLastName(UserLogin userlogin, ref string taxId, ref string lastName, string sql)
        {
            using DbReader reader = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, sql);
            if (reader.Read())
            {
                taxId = reader.GetString("TAX_ID");
                lastName = reader.GetString("LAST_NAME");
            }
        }

        /// <summary>
        /// ValidateBankAccountNames.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="rM1099">rM1099.</param>
        /// <param name="entiyId">entiyId.</param>
        /// <returns>message.</returns>
        private string ValidateBankAccountNames(UserLogin userlogin, RM1099 rM1099, List<int> entiyId)
        {
            StringBuilder sql = new StringBuilder();
            List<string> accList = new List<string>();
            StringBuilder inClause = new StringBuilder();
            string invalidAccount = string.Empty;
            string message = string.Empty;
            sql.Append("SELECT ACCOUNT_NAME,OWNER_EID FROM ACCOUNT WHERE ACCOUNT_ID IN ( ");

            foreach (var item in rM1099.BankAccountsA.Select(items => items.Id))
            {
                if (string.IsNullOrEmpty(inClause.ToString()))
                {
                    inClause.Append(item);
                }
                else
                {
                    inClause.Append("," + item);
                }
            }

            if (!string.IsNullOrEmpty(inClause.ToString()))
            {
                inClause.Append(" )");
            }

            sql.Append(inClause);
            using DbReader reader = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
            while (reader.Read())
                {
                    int ownerId = Convert.ToInt32(reader.GetValue("OWNER_EID"));
                    string accName = Convert.ToString(reader.GetValue("ACCOUNT_NAME"));
                    bool isOwnerId = entiyId.Any(id => id == ownerId);
                    if (!isOwnerId)
                    {
                    accList.Add(accName);
                    }
                }

            invalidAccount = string.Join(",", accList);
            if (accList.Count == 1)
            {
                string appendIs = Globalization.GetString("Ten99BankAccErr.Is", userlogin.ClientId);
                message = string.Format(Globalization.GetString("Ten99BankAccErr", userlogin.ClientId), invalidAccount, appendIs);
            }
            else if (accList.Count > 1)
            {
                string appendAre = Globalization.GetString("Ten99BankAccErr.Are", userlogin.ClientId);
                message = string.Format(Globalization.GetString("Ten99BankAccErr", userlogin.ClientId), invalidAccount, appendAre);
            }

            return message;
        }
    }
}
