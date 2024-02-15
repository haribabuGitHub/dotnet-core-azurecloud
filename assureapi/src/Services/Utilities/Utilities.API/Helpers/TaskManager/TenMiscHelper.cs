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
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.ExtractTool.Models;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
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
        /// Sets the org level.
        /// </summary>
        /// <param name="orgEntityTblId">The org entity table identifier.</param>
        /// <returns>Org Level.</returns>
        public static string SetOrgLevel(string orgEntityTblId)
        {
            var setOrgLevel = orgEntityTblId switch
            {
                "1005" => "CLIENT_EID",
                "1006" => "COMPANY_EID",
                "1007" => "OPERATION_EID",
                "1008" => "REGION_EID",
                "1009" => "DIVISION_EID",
                "1010" => "LOCATION_EID",
                "1011" => "FACILITY_EID",
                "1012" => "DEPARTMENT_EID",
                _ => "DEPARTMENT_EID",
            };
            return setOrgLevel;
        }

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
            ImportExtractOptions optionSet = helper.GetOptionsetConfigJson(optionsetId, TMConstants.TenMISCTaskNameConst, subTaskType, userLogin.DatabaseId, configName);
            if (optionSet != null && !string.IsNullOrEmpty(optionSet.ConfigJson))
            {
                try
                {
                    rM1099 = JsonConvert.DeserializeObject<RM1099>(optionSet.ConfigJson);
                    rM1099.OptionSetName = optionSet.OptionSetName;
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

            this.BindEntityRole(rM1099, userLogin);

            return rM1099;
        }

        /// <summary>
        /// Get Bind entity role.
        /// </summary>
        /// <param name="objRequest">objRequest.</param>
        /// <param name="userlogin">userlogin.</param>
        public void BindEntityRole(RM1099 objRequest, UserLogin userlogin)
        {
            SysSettings sysSettingsGlobal = new SysSettings(userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);

            objRequest.IsEntityRole = sysSettingsGlobal.UseEntityRole;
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
                    ConfigName = TMConstants.TenMISCTaskNameConst,
                };
                objTMModel.ExtractToolOptionSetCollection = this.MiscExtractOptionSet(rM1099, userLogin);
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

        /// <summary>
        /// MiscExtractOptionSet.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <param name="objUser">objUser.</param>
        /// <returns>ExtractToolsOptionset.</returns>
        private ExtractOptionSetCollection MiscExtractOptionSet(RM1099 rM1099, UserLogin objUser)
        {
            ExtractOptionSetCollection extractToolOptionSetCollection = new ExtractOptionSetCollection();
            this.SetOptionSet(rM1099, extractToolOptionSetCollection, objUser);
            return extractToolOptionSetCollection;
        }

        /// <summary>
        /// SetOptionSetForClaim.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <param name="extractToolOptionSetCollection">extractToolOptionSetCollection.</param>
        /// <param name="objUser">objUser.</param>
        private void SetOptionSet(RM1099 rM1099, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            this.Add1099OptionSetFields(rM1099, extractToolOptionSetCollection, objUser);
        }

        private void Add1099OptionSetFields(RM1099 rM1099, ExtractOptionSetCollection extractToolOptionSetCollection, UserLogin objUser)
        {
            ExtractOptionset objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            OptionSetExtractRecordsDetails extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            List<ExtractOptionset> lts = new List<ExtractOptionset>();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);

            objExtractToolsOption.Identifier = "1099Data";
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, false, objUser));

            // add one more criteria for getting payments with out claim link
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, true, objUser));
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            lts.Add(objExtractToolsOption);

            objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            objExtractToolsOption.Identifier = "1099NEC";
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, false, objUser));

            // add one more criteria for getting payments with out claim link
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, true, objUser));
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            lts.Add(objExtractToolsOption);

            objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";
            objExtractToolsOption.Identifier = "1099Payees";
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, false, objUser));

            // add one more criteria for getting payments with out claim link
            extractRecord.FilterCriteria.Add(this.CreateFilterCriteriaFor1099ExtractOptionset(rM1099, true, objUser));
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            lts.Add(objExtractToolsOption);

            objExtractToolsOption = new ExtractOptionset();
            objExtractToolsOption.Identifier = "1099Org";
            objExtractToolsOption.optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
            extractRecord = new OptionSetExtractRecordsDetails();
            extractRecord.ExtractIdentifier = "Default";

            extractRecord.FilterCriteria.Add(this.Create1099OptionsetforOrg(rM1099, objHelper));
            objExtractToolsOption.optionSetExtractRecordsDetails.Add(extractRecord);
            lts.Add(objExtractToolsOption);
            extractToolOptionSetCollection.OptionSetArray = lts;
        }

        private FilterCriteria CreateFilterCriteriaFor1099ExtractOptionset(RM1099 rM1099, bool exportPaymentsWithOutClaimLink, UserLogin objUser)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            ImportExtractHelper objHelper = new ImportExtractHelper(objUser);
            SysSettings objSysSettings = new SysSettings(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);
            LocalCache objCache = new LocalCache(objUser.objRiskmasterDatabase.ConnectionString, objUser.ClientId, objUser.Configuration, objUser.ConnectionStrings);

            this.AddDates(rM1099, filterCriteria, objHelper);

            this.AddExportPaymentsWithOutClaimLink(rM1099, filterCriteria, objHelper);

            // RollUp Payments on Export
            this.AddRollUpPaymentsonExport(rM1099, filterCriteria, objHelper);

            // Export Payees with Total Paid
            this.AddExportPayeeswithTotalPaid(rM1099, filterCriteria, objHelper);

            // Export Printed Payments Only
            this.AddExportPrintedPaymentsOnly(rM1099, filterCriteria, objHelper, objCache);

            // Export Payees based on 1099 Flag
            this.AddExportPayeesbasedon1099Flag(rM1099, filterCriteria, objHelper);

            // Include EntityID into Payee File
            this.AddIncludeEntityIDintoPayeeFile(rM1099, filterCriteria, objHelper);

            // Exclude Deleted Entities
            this.AddExcludeDeletedEntities(rM1099, filterCriteria, objHelper);

            // Use Double Quotes
            this.AddUseDoubleQuotes(rM1099, filterCriteria, objHelper);

            // Ignore TaxID Errors
            this.AddIgnoreTaxIDErrors(rM1099, filterCriteria, objHelper);

            this.AddTransactionType(rM1099, filterCriteria, objHelper, objCache);

            // Box6 Medical Reserve Type
            this.AddBox6MedicalReserveType(rM1099, filterCriteria, objHelper);

            // Box6 combined Entity category/Entity type/people Type
            this.AddBox6EntityType(rM1099, filterCriteria, objHelper, objSysSettings);

            // Box 10 Transaction Type
            this.AddBox10TransactionType(rM1099, filterCriteria, objHelper);

            // Box 13 Transaction Type
            this.AddBox13TransactionType(rM1099, filterCriteria, objHelper);

            // Export Specific Bank Accounts OR Bank Account Names
            this.AddExportSpecificBankAccounts(rM1099, filterCriteria, objHelper);

            this.AddPaymentFlag(filterCriteria, objHelper);
            this.AddVoidFlag(filterCriteria, objHelper);
            this.AddStopPayFlag(filterCriteria, objHelper);

            if (!exportPaymentsWithOutClaimLink)
            {
                // Export Specific LOB
                this.AddExportSpecificLOB(rM1099, filterCriteria, objHelper);

                // Payers to Export Data For
                this.AddPayerstoExportDataFor(rM1099, filterCriteria, objHelper, objCache, objUser);
            }
            else
            {
                // Export Payments without Claim Link
                this.AddExportPaymentswithoutClaimLink(filterCriteria, objHelper);
            }

            return filterCriteria;
        }

        /// <summary>
        /// For filter Export Payments with out link.
        /// </summary>
        /// <param name="reserveTypeA">reserveTypeA.</param>
        private void TransTypeforReserveId(List<Codes> reserveTypeA, List<Codes> lst, LocalCache objCache)
        {
            List<string> categoryIds = new List<string>();
            foreach (var item in reserveTypeA)
            {
                categoryIds.Add(objCache.GetChildCodeIds(objCache.GetTableId("TRANS_TYPES"), item.Id));
            }

            if (categoryIds.Count > 0)
            {
                categoryIds.RemoveAll(id => id == string.Empty);
                string ids = string.Join(",", categoryIds);
                var query = from val in ids.Split(',')
                            select int.Parse(val);
                if (query != null)
                {
                foreach (var item in query)
                {
                    if (item.ToString() != string.Empty)
                    {
                        Codes codes = new Codes
                        {
                            Id = Conversion.ConvertStrToInteger(item.ToString()),
                        };
                        lst.Add(codes);
                        }
                    }
                }
            }
        }

        // Date From/To
        private void AddDates(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|DATE_OF_CHECK", "BETWEEN", "Payment Search->Funds->Funds->Check Date", TMConstants.DateFieldType, rM1099.DateFrom, rM1099.DateTo);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
        }

        // RollUp Payments on Export
        private void AddRollUpPaymentsonExport(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("RollUpPaymentsonExport", rM1099.RollUpPayments));
        }

        // Export Payments with out claim link
        private void AddExportPaymentsWithOutClaimLink(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ExportPaymentsWithoutClaim", rM1099.ExportPaymentsWithoutClaim));
        }

        // Export Payees with Total Paid
        private void AddExportPayeeswithTotalPaid(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ExportPayeeswithTotalPaid", rM1099.ExportPayeesWithTotalPaid));
        }

        // Export Printed Payments Only
        private void AddExportPrintedPaymentsOnly(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper, LocalCache objCache)
        {
            Dictionary<string, object> dictParams;
            if (rM1099.ExportPrintedPaymentsOnly)
            {
                List<Codes> lstcodes = new List<Codes>();
                objHelper.SetCodelist("P", "CHECK_STATUS", objCache, lstcodes);
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|STATUS_CODE", "=", "Payment Search->Funds->Funds->Check Status", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "CHECK_STATUS", lstcodes));
            }

            // Exclude Payments to Org Hierarchy
            if (rM1099.ExcludePaymentsToOrgHier && rM1099.ExcludePaymentsToClaimants)
            {
                List<Codes> lstcodes = new List<Codes>();
                objHelper.SetCodelist("H", "PAYEE_TYPE", objCache, lstcodes);
                objHelper.SetCodelist("C", "PAYEE_TYPE", objCache, lstcodes);
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS_X_PAYEE|PAYEE_TYPE_CODE", "<>", "Payment Search->FUNDS_X_PAYEE->Funds Payees->Payee Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "DEPARTMENT", lstcodes));
            }
            else if (rM1099.ExcludePaymentsToOrgHier)
            {
                List<Codes> lstcodes = new List<Codes>();
                objHelper.SetCodelist("H", "PAYEE_TYPE", objCache, lstcodes);
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS_X_PAYEE|PAYEE_TYPE_CODE", "<>", "Payment Search->FUNDS_X_PAYEE->Funds Payees->Payee Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "DEPARTMENT", lstcodes));
            }
            else if (rM1099.ExcludePaymentsToClaimants)
            {
                List<Codes> lstcodes = new List<Codes>();
                objHelper.SetCodelist("C", "PAYEE_TYPE", objCache, lstcodes);
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS_X_PAYEE|PAYEE_TYPE_CODE", "<>", "Payment Search->FUNDS_X_PAYEE->Funds Payees->Payee Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "DEPARTMENT", lstcodes));
            }
        }

        // Export Payees based on 1099 Flag
        private void AddExportPayeesbasedon1099Flag(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ExportPayeesbasedon1099Flag", rM1099.CheckRM1099Flag));
        }

        // Include EntityID into Payee File
        private void AddIncludeEntityIDintoPayeeFile(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS_X_PAYEE|PAYEE_EID", rM1099.IncludeEIDInPayeeFile, "Payment Search->FUNDS_X_PAYEE->Funds Payees->Payee Eid"));
        }

        // Exclude Deleted Entities
        private void AddExcludeDeletedEntities(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
           filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ExcludeDeletedEntities", rM1099.ExcludeDeletedEntities));
        }

        // Export Payments without Claim Link
        private void AddExportPaymentswithoutClaimLink(FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            List<SearchInputValues> svalues = new List<SearchInputValues>();
            svalues.Add(new SearchInputValues() { Value = "0" });
            svalues.Add(new SearchInputValues() { Value = "null" });
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|CLAIM_ID", "=", "Payment Search->Funds->Funds->Claim Id", TMConstants.NumericFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, svalues));
        }

        // Payers to Export Data For
        private FilterCriteria Create1099OptionsetforOrg(RM1099 rM1099, ImportExtractHelper objHelper)
        {
            FilterCriteria filterCriteria = new FilterCriteria();
            List<SearchInputValues> svalues = new List<SearchInputValues>();
            foreach (var items in rM1099.PayersToExportA)
            {
                svalues.Add(new SearchInputValues() { Value = items.Id.ToString() });
            }

            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("ENTITY|ENTITY|ENTITY_ID", "=", "People/Entity Search->ENTITY->Entity/People Info->Entity Id", TMConstants.NumericFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null, svalues));
            this.AddFromAndToDates(rM1099, filterCriteria, objHelper);
            this.AddUseDoubleQuotes(rM1099, filterCriteria, objHelper);
            return filterCriteria;
        }

        private void AddFromAndToDates(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("FromDate", rM1099.DateFrom));
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("ToDate", rM1099.DateTo));
        }

        // Use Double Quotes
        private void AddUseDoubleQuotes(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            if (rM1099.UseDoubleQuotes)
            {
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("WrapFormatFIXEDLENGTH", "\""));
            }

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("WrapFormatEXCEL", "None"));
        }

        // Ignore TaxID Errors
        private void AddIgnoreTaxIDErrors(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("IgnoreTaxIDErrors", rM1099.IgnoreTaxIDErrors));
        }

        private void AddTransactionType(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper, LocalCache objCache)
        {
            if (!rM1099.ExportAllPymts)
            {
                List<Codes> lst = new List<Codes>();
                List<Codes> lstCodeId;
                if ((rM1099?.TransactionTypeA?.Count == 0 && rM1099?.ReserveTypeA?.Count == 0) && rM1099?.ExcludeTransactionTypeBox.Count > 0)
                {
                    this.AddExcludedTransactionType(rM1099.ExcludeTransactionTypeBox, filterCriteria, objHelper);
                }

                if (rM1099?.TransactionTypeA?.Count > 0 && rM1099?.ReserveTypeA?.Count > 0)
                {
                    this.TransTypeforReserveId(rM1099.ReserveTypeA, lst, objCache);
                    lstCodeId = rM1099.TransactionTypeA.Concat(lst).ToList();
                    this.RemoveCommanTransaction(rM1099.ExcludeTransactionTypeBox, lstCodeId);
                    this.SetOptionSetFortTransaction(lstCodeId, filterCriteria, objHelper, rM1099.ExcludeTransactionTypeBox);
                }
                else if (rM1099?.ReserveTypeA?.Count > 0)
                {
                    this.TransTypeforReserveId(rM1099.ReserveTypeA, lst, objCache);
                    this.RemoveCommanTransaction(rM1099.ExcludeTransactionTypeBox, lst);
                    this.SetOptionSetFortTransaction(lst, filterCriteria, objHelper, rM1099?.ExcludeTransactionTypeBox);
                }
                else if (rM1099?.TransactionTypeA?.Count > 0)
                {
                    this.RemoveCommanTransaction(rM1099.ExcludeTransactionTypeBox, rM1099.TransactionTypeA);
                    this.SetOptionSetFortTransaction(rM1099.TransactionTypeA, filterCriteria, objHelper, rM1099?.ExcludeTransactionTypeBox);
                }
            }
            else if (rM1099?.ExcludeTransactionTypeBox.Count > 0)
            {
                this.AddExcludedTransactionType(rM1099.ExcludeTransactionTypeBox, filterCriteria, objHelper);
            }
        }

        /// <summary>
        /// SetOptionSetFortTransaction.
        /// </summary>
        /// <param name="lstCodeId">lstCodeId.</param>
        /// <param name="filterCriteria">filterCriteria.</param>
        /// <param name="objHelper">objHelper.</param>
        /// <param name="excludeTransactionTypeBox">excludeTransactionTypeBox.</param>
        private void SetOptionSetFortTransaction(List<Codes> lstCodeId, FilterCriteria filterCriteria, ImportExtractHelper objHelper, List<Codes> excludeTransactionTypeBox)
        {
            if (lstCodeId.Count > 0)
            {
                Dictionary<string, object> dictParams;
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS_TRANS_SPLIT|TRANS_TYPE_CODE", "=", "Payment Search->Funds - Splits->Funds Detail->Transaction Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "TRANS_TYPES", lstCodeId));
            }
            else if (excludeTransactionTypeBox.Count > 0)
            {
                this.AddExcludedTransactionType(excludeTransactionTypeBox, filterCriteria, objHelper);
            }
        }

        /// <summary>
        /// RemoveCommanTransaction.
        /// </summary>
        /// <param name="excludeTransactionTypeBox">excludeTransactionTypeBox.</param>
        /// <param name="lstCodeId">lstCodeId.</param>
        private void RemoveCommanTransaction(List<Codes> excludeTransactionTypeBox, List<Codes> lstCodeId)
        {
            if (excludeTransactionTypeBox.Count > 0)
            {
                var commanResult = from typeBox in excludeTransactionTypeBox
                                   join typeA in lstCodeId
                                   on typeBox.Id equals typeA.Id
                                   select typeBox;

                if (commanResult != null)
                {
                    foreach (var item in commanResult.ToList())
                    {
                        lstCodeId.RemoveAll(x => x.Id == item.Id);
                    }
                }
            }
        }

        // Export Specific LOB
        private void AddExportSpecificLOB(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|CLAIM|LINE_OF_BUS_CODE", "=", "Payment Search->Claim->Claim Info->Line of Business", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "LINE_OF_BUSINESS", rM1099.LineOfBusinessA));
        }

        // Box6 Medical Reserve Type
        private void AddBox6MedicalReserveType(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            List<int> lstBoxIds = rM1099.MedicalReserveTypeBox6A.Select(x => x.Id).ToList();
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Box6MedicalReserveType", lstBoxIds));
        }

        private void AddBox6EntityType(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper, SysSettings objSysSettings)
        {
            List<Codes> lstCodeId;

            if (objSysSettings.UseEntityRole)
            {
                lstCodeId = rM1099.Box6EntityCategoryA.ToList();
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Box6EntityType", lstCodeId));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDS_X_PAYEE_ENTITY|ENTITY_TABLE_ID", false, "Payment Search->Funds Payees->Type", true, false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDSXPAYEE_PARENT1099_ENTITY|ENTITY_TABLE_ID", false, "Payment Search->Funds Payees->Payee-1099Parent Type", true, false));
            }
            else
            {
                lstCodeId = rM1099.Box6PeopleTypeA.Concat(rM1099.Box6EntityTypeA).ToList();
                filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Box6EntityType", lstCodeId));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|ENTITY_X_CATEGORY|CODE_ID", false, "Payment Search->ENTTITY CATEGORY->Funds Payees->Category", true, false));
                filterCriteria.DisplayFields.Add(objHelper.AddOptionsetDisplayField("FUNDS|FUNDSXPAYEE_PARENT1099_CATEGORY|CODE_ID", false, "Payment Search->Funds Payees->Payee-1099Parent Category", true, false));
            }
        }

        // Box 10 Transaction Type
        private void AddBox10TransactionType(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            List<int> lstBoxIds = rM1099.TransactionTypeBox14A.Select(x => x.Id).ToList();
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Box10TransactionType", lstBoxIds));
        }

        // Box 13 Transaction Type
        private void AddBox13TransactionType(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            List<int> lstBoxIds = rM1099.TransactionTypeBox13A.Select(x => x.Id).ToList();
            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("Box13TransactionType", lstBoxIds));
        }

        // Excluded Transaction Type
        private void AddExcludedTransactionType(List<Codes> excludeTransactionTypeBox, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS_TRANS_SPLIT|TRANS_TYPE_CODE", "<>", "Payment Search->Funds - Splits->Funds Detail->Transaction Type", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "TRANS_TYPES", excludeTransactionTypeBox));
        }

        // Payers to Export Data For
        private void AddPayerstoExportDataFor(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper, LocalCache objCache, UserLogin userLogin)
        {
            Dictionary<string, object> dictParams;
            List<Codes> deptIds = new List<Codes>();
            Codes childCodes = new Codes();
            StringBuilder orgChilren = new StringBuilder();
            Dictionary<int, int> dicDeptIDAndParentId = new Dictionary<int, int>();
            rM1099.PayersToExportA.ForEach(payer =>
            {
                int orgTableId = objCache.GetOrgTableId(payer.Id);
                if (string.IsNullOrEmpty(orgChilren.ToString()))
                {
                    orgChilren.Append(this.GetOrgHierarchyDepartments(payer.Id, orgTableId, userLogin, ref dicDeptIDAndParentId));
                }
                else
                {
                    string departmentsIds = this.GetOrgHierarchyDepartments(payer.Id, orgTableId, userLogin, ref dicDeptIDAndParentId);
                    if (!string.IsNullOrEmpty(departmentsIds))
                    {
                        orgChilren.Append("," + departmentsIds);
                    }
                }
            });

            string[] arr = orgChilren.ToString().Split(",");
            for (int i = 0; i < arr.Length; i++)
            {
                Codes codes = new Codes
                {
                    Id = Conversion.ConvertStrToInteger(arr[i]),
                };
                deptIds.Add(codes);
            }

            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|EVENT|DEPT_EID", "=", "Payment Search->EVENT->Funds->Department", TMConstants.CodeFieldType, string.Empty, string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, null, deptIds));

            filterCriteria.AdditionalSettings.Add(objHelper.SetAdditionalSettings("PayersForExport", dicDeptIDAndParentId));
        }

        /// <summary>
        /// Gets the org hierarchy departments.
        /// </summary>
        /// <param name="orgEntityId">The org entity identifier.</param>
        /// <param name="orgEntityLevel">The org entity level.</param>
        /// <returns>Hierarchy Departments.</returns>
        private string GetOrgHierarchyDepartments(int orgEntityId, int orgEntityLevel, UserLogin userlogin, ref Dictionary<int, int> dicDeptIDAndParentId)
        {
            string querySql;

            string searchEntityLevel = SetOrgLevel(orgEntityLevel.ToString());
            StringBuilder departmentIds = new StringBuilder();

            querySql = string.Format("SELECT DISTINCT DEPARTMENT_EID FROM ORG_HIERARCHY WHERE {0} = {1}", searchEntityLevel, orgEntityId);

            using DbReader objDb = DbFactory.GetDbReader(userlogin.objRiskmasterDatabase.ConnectionString, querySql);
            while (objDb.Read())
            {
                if (!dicDeptIDAndParentId.ContainsKey(objDb.GetInt32("DEPARTMENT_EID")))
                {
                    if (string.IsNullOrEmpty(departmentIds.ToString()))
                    {
                        departmentIds.Append(objDb.GetInt32("DEPARTMENT_EID"));
                        dicDeptIDAndParentId.Add(objDb.GetInt32("DEPARTMENT_EID"), orgEntityId);
                    }
                    else
                    {
                        departmentIds.Append("," + objDb.GetInt32("DEPARTMENT_EID"));
                        dicDeptIDAndParentId.Add(objDb.GetInt32("DEPARTMENT_EID"), orgEntityId);
                    }
                }
            }

            return departmentIds.ToString();
        }

        // Export Specific Bank Accounts OR Bank Account Names
        private void AddExportSpecificBankAccounts(RM1099 rM1099, FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            if (rM1099.SpecifcBankAcCheckbox)
            {
                Dictionary<string, object> dictParams;
                dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|ACCOUNT_ID", "=", "Payment Search->Funds->Funds->Account Lookup", TMConstants.CodeFieldType, string.Empty, string.Empty);
                filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, "ACCOUNT", rM1099.BankAccountsA));
            }
        }

        private void AddPaymentFlag(FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|PAYMENT_FLAG", "=", "Payment Search->Funds->Funds->Payment?", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
        }

        private void AddVoidFlag(FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|VOID_FLAG", "<>", "Payment Search->Funds->Funds->Void Flag", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
        }

        private void AddStopPayFlag(FilterCriteria filterCriteria, ImportExtractHelper objHelper)
        {
            Dictionary<string, object> dictParams;
            dictParams = objHelper.SetOptionsetFieldParam("FUNDS|FUNDS|STOP_PAY_FLAG", "<>", "Payment Search->Funds->Funds->Stop Pay?", TMConstants.BooleanFieldType, "true", string.Empty);
            filterCriteria.SearchFields.Add(objHelper.AddOptionsetField(dictParams, string.Empty, null));
        }
    }
}
