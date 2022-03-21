// <copyright file="TaskManagerOptionSet.cs" company="PlaceholderCompany">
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
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Task Manager Helper.
    /// </summary>
    public partial class TaskManagerHelper
    {
        /// <summary>
        /// UserLogin.
        /// </summary>
        private readonly UserLogin userLogin;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerHelper"/> class.
        /// </summary>
        public TaskManagerHelper()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerHelper"/> class.
        /// </summary>
        /// <param name="usLogin">usLogin.</param>
        public TaskManagerHelper(UserLogin usLogin)
        {
            this.userLogin = usLogin;
        }

        /// <summary>
        /// Get 1099 XML.
        /// </summary>
        /// <param name="rM1099">rM1099.</param>
        /// <returns>string.</returns>
        public string Get1099XML(RM1099 rM1099)
        {
            StringBuilder sXml = new StringBuilder("<RM1099>");
            sXml = sXml.Append("<Fiscal_Year>");
            sXml = sXml.Append(rM1099.FiscalYear);
            sXml = sXml.Append("</Fiscal_Year><Date_From>");
            sXml = sXml.Append(rM1099.DateFrom);
            sXml = sXml.Append("</Date_From><Date_To>");
            sXml = sXml.Append(rM1099.DateTo);
            sXml = sXml.Append("</Date_To><Date_Range>");
            sXml = sXml.Append(rM1099.DateRange ? 1 : 0);
            sXml = sXml.Append("</Date_Range><Export_Payees_With_TotalPaid>");
            sXml = sXml.Append(rM1099.ExportPayeesWithTotalPaid);
            sXml = sXml.Append("</Export_Payees_With_TotalPaid><Payee_File>");
            sXml = sXml.Append(rM1099.PayeeFile);
            sXml = sXml.Append("</Payee_File><Data_File>");
            sXml = sXml.Append(rM1099.DataFile);
            sXml = sXml.Append("</Data_File><Log_File>");
            sXml = sXml.Append(rM1099.LogFile);
            sXml = sXml.Append("</Log_File><Payers_To_Export>");
            sXml = sXml.Append(rM1099.PayersToExport);
            sXml = sXml.Append("</Payers_To_Export><Bank_Accounts>");
            sXml = sXml.Append(rM1099.BankAccounts);
            sXml = sXml.Append("</Bank_Accounts><Export_Printed_Payments_Only>");
            sXml = sXml.Append(rM1099.ExportPrintedPaymentsOnly ? 1 : 0);
            sXml = sXml.Append("</Export_Printed_Payments_Only><Export_Payments_Without_Claim>");
            sXml = sXml.Append(rM1099.ExportPaymentsWithoutClaim ? 1 : 0);
            sXml = sXml.Append("</Export_Payments_Without_Claim><Exclude_Payments_To_OrgHier>");
            sXml = sXml.Append(rM1099.ExcludePaymentsToOrgHier ? 1 : 0);
            sXml = sXml.Append("</Exclude_Payments_To_OrgHier><Exclude_Payments_To_Claimants>");
            sXml = sXml.Append(rM1099.ExcludePaymentsToClaimants ? 1 : 0);
            sXml = sXml.Append("</Exclude_Payments_To_Claimants><Exclude_Deleted_Entities>");
            sXml = sXml.Append(rM1099.ExcludeDeletedEntities ? 1 : 0);
            sXml = sXml.Append("</Exclude_Deleted_Entities><RollUp_Payments>");
            sXml = sXml.Append(rM1099.RollUpPayments ? 1 : 0);
            sXml = sXml.Append("</RollUp_Payments><Ignore_TaxID_Errors>");
            sXml = sXml.Append(rM1099.IgnoreTaxIDErrors ? 1 : 0);
            sXml = sXml.Append("</Ignore_TaxID_Errors><Check_RM1099_Flag>");
            sXml = sXml.Append(rM1099.CheckRM1099Flag ? 1 : 0);
            sXml = sXml.Append("</Check_RM1099_Flag><Include_EID_In_Payee_File>");
            sXml = sXml.Append(rM1099.IncludeEIDInPayeeFile ? 1 : 0);
            sXml = sXml.Append("</Include_EID_In_Payee_File><ExportAllPymts>");
            sXml = sXml.Append(rM1099.ExportAllPymts ? 1 : 0);
            sXml = sXml.Append("</ExportAllPymts><Transaction_Type>");
            sXml = sXml.Append(rM1099.TransactionType);
            sXml = sXml.Append("</Transaction_Type><Reserve_Type>");
            sXml = sXml.Append(rM1099.ReserveType);
            sXml = sXml.Append("</Reserve_Type><Line_Of_Business>");
            sXml = sXml.Append(rM1099.LineOfBusiness);
            sXml = sXml.Append("</Line_Of_Business><Transaction_Type_Box13>");
            sXml = sXml.Append(rM1099.TransactionTypeBox13);
            sXml = sXml.Append("</Transaction_Type_Box13><Transaction_Type_Box14>");
            sXml = sXml.Append(rM1099.TransactionTypeBox14);
            sXml = sXml.Append("</Transaction_Type_Box14><Medical_Reserve_Type_Box6>");
            sXml = sXml.Append(rM1099.MedicalReserveTypeBox6);
            sXml = sXml.Append("</Medical_Reserve_Type_Box6><Use_Double_Quotes>");
            sXml = sXml.Append(rM1099.UseDoubleQuotes ? 1 : 0);
            sXml = sXml.Append("</Use_Double_Quotes><Monthly_Extract>");
            sXml = sXml.Append(rM1099.MonthlyExtract ? 1 : 0);
            sXml = sXml.Append("</Monthly_Extract><Weekly_Extract>");
            sXml = sXml.Append(rM1099.WeeklyExtract ? 1 : 0);
            sXml = sXml.Append("</Weekly_Extract><Exclude_Transaction_Type>");
            sXml = sXml.Append(rM1099.ExcludeTransactionType);
            sXml = sXml.Append("</Exclude_Transaction_Type><Specifc_BankAc_Checkbox>");
            sXml = sXml.Append(rM1099.SpecifcBankAcCheckbox ? 1 : 0);
            sXml = sXml.Append("</Specifc_BankAc_Checkbox></RM1099>");
            return sXml.ToString();
        }

        /// <summary>
        /// Deletes the da staging database entries.
        /// </summary>
        /// <param name="scheduleId">The schedule identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        public void DeleteDAStagingDatabaseEntries(int scheduleId, string taskmanagerConnectionString)
        {
            string sSQL = "SELECT OPTIONSET_ID FROM TM_SCHEDULE WHERE (TASK_TYPE_ID = (SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME = 'DIS' ))"
                          + " AND SCHEDULE_ID = " + scheduleId;

            int optionSetID = 0;
            using DbReader objreader = DbFactory.ExecuteReader(taskmanagerConnectionString, sSQL);
            if (objreader.Read())
            {
                optionSetID = Conversion.ConvertStrToInteger(objreader.GetString("OPTIONSET_ID"));
            }

            if (optionSetID > 0)
            {
                sSQL = "SELECT NAME FROM SYS.TABLES";

                using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sSQL);
                while (reader.Read())
                {
                    sSQL = string.Format(@"DELETE FROM [{0}] WHERE OPTIONSET_ID = {1}", reader.GetString("NAME"), optionSetID);
                    DbFactory.ExecuteNonQuery(taskmanagerConnectionString, sSQL);
                }
            }
        }

        /// <summary>
        /// TaxIDExists.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="entityId">entityId.</param>
        /// <returns>string value.</returns>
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
        /// Is Option Set Allowed.
        /// </summary>
        /// <param name="taskTypeText">The taskTypeText.</param>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">the connection string.</param>
        /// <returns>true/false.</returns>
        public bool IsOptionSetAllowed(string taskTypeText, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            bool isAllowed = false;
            List<string> lstModuleName = new TaskManagerImplementation().GetTaskList(userLogin, configuration, connectionStrings).Where(x => x.Label.Replace(" ", string.Empty).Equals(taskTypeText, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.SystemModuleName).ToList();
            isAllowed = lstModuleName[0].Equals("ToolsPageAPIRedirection", StringComparison.InvariantCultureIgnoreCase) || lstModuleName[0].Equals("DAPageAPIRedirection", StringComparison.InvariantCultureIgnoreCase);
            return isAllowed;
        }
    }
}
