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
    using System.Xml;
    using Claims.Cache;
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
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.FiscalYear) ? "<Fiscal_Year/>" : $"<Fiscal_Year>{rM1099.FiscalYear}</Fiscal_Year>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.DateFrom) ? "<Date_From/>" : $"<Date_From>{rM1099.DateFrom}</Date_From>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.DateTo) ? "<Date_To/>" : $"<Date_To>{rM1099.DateTo}</Date_To>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.PayeeFile) ? "<Payee_File/>" : $"<Payee_File>{rM1099.PayeeFile}</Payee_File>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.PayerFile) ? "<Payer_File/>" : $"<PayerFile>{rM1099.PayerFile}</Payer_File>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.DataFile) ? "<Data_File/>" : $"<Data_File>{rM1099.DataFile}</Data_File>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.LogFile) ? "<Log_File/>" : $"<Log_File>{rM1099.LogFile}</Log_File>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.PayersToExport) ? "<Payers_To_Export/>" : $"<Payers_To_Export>{rM1099.PayersToExport}</Payers_To_Export>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.BankAccounts) ? "<Bank_Accounts/>" : $"<Bank_Accounts>{rM1099.BankAccounts}</Bank_Accounts>");
            sXml.AppendFormat("<Export_Printed_Payments_Only>{0}</Export_Printed_Payments_Only>", rM1099.ExportPrintedPaymentsOnly ? 1 : 0);
            sXml.AppendFormat("<Export_Payments_Without_Claim>{0}</Export_Payments_Without_Claim>", rM1099.ExportPaymentsWithoutClaim ? 1 : 0);
            sXml.AppendFormat("<Exclude_Payments_To_OrgHier>{0}</Exclude_Payments_To_OrgHier>", rM1099.ExcludePaymentsToOrgHier ? 1 : 0);
            sXml.AppendFormat("<Exclude_Payments_To_Claimants>{0}</Exclude_Payments_To_Claimants>", rM1099.ExcludePaymentsToClaimants ? 1 : 0);
            sXml.AppendFormat("<Exclude_Deleted_Entities>{0}</Exclude_Deleted_Entities>", rM1099.ExcludeDeletedEntities ? 1 : 0);
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.ExportPayeesWithTotalPaid) ? "<Export_Payees_With_TotalPaid/>" : $"<Export_Payees_With_TotalPaid>{rM1099.ExportPayeesWithTotalPaid}</Export_Payees_With_TotalPaid>");
            this.Add1099Fields(rM1099, sXml);
            sXml.Append("</RM1099>");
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
            isAllowed = lstModuleName[0].Equals("ToolsPageAPIRedirection", StringComparison.InvariantCultureIgnoreCase) || this.IsDAJob(taskTypeText);
            return isAllowed;
        }

        /// <summary>
        /// Get Custom Task Details.
        /// </summary>
        /// <param name="taskId">The task id.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>list of Custom Task.</returns>
        public Tasks GetCustomTaskDetails(int taskId, string connectionString, UserLogin userLogin)
        {
            Tasks taskType = default;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "tasktypeid", taskId },
            };
            string sql = "SELECT NAME, SYSTEM_MODULE_NAME, CONFIG, TASK_TYPE_ID FROM TM_TASK_TYPE WHERE IS_UX_JOB = 1 AND TASK_TYPE_ID =~tasktypeid~";
            using DbReader reader = DbFactory.ExecuteReader(connectionString, sql, dictParams);
            while (reader.Read())
            {
                taskType = new Tasks
                {
                    TaskName = reader.GetString("NAME"),
                    TaskId = reader.GetInt32("TASK_TYPE_ID"),
                    Arguments = this.ConvertXMLToDictionary(reader.GetString("CONFIG")),
                    CustomTaskType = this.SetCustomTaskType(reader.GetString("CONFIG"), userLogin),
                };
            }

            return taskType;
        }

        /// <summary>
        /// Convert XML To Dictionary.
        /// </summary>
        /// <param name="configXML">The configXML.</param>
        /// <returns>Custom Task.</returns>
        private Dictionary<string, string> ConvertXMLToDictionary(string configXML)
        {
            XmlDocument xml = new XmlDocument();
            xml.LoadXml(configXML);
            XmlNodeList resources = xml.SelectNodes("Task/Args/arg");
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            foreach (XmlNode node in resources)
            {
                dictionary.Add(node.Attributes["key"].Value, node.InnerText);
            }

            return dictionary;
        }

        /// <summary>
        /// Set Custom Task Type.
        /// </summary>
        /// <param name="configXML">configXML.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>customTask.</returns>
        private Codes SetCustomTaskType(string configXML, UserLogin userLogin)
        {
            XmlDocument xml = new XmlDocument();
            XmlNode taskNode;
            string customTaskType = string.Empty;

            xml.LoadXml(configXML);

            taskNode = xml.SelectSingleNode("Task");

            if (taskNode.Attributes["CustomTaskType"] != null)
            {
               customTaskType = taskNode.Attributes["CustomTaskType"].Value;
            }

            Codes customTask = new Codes();
            using (LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings))
            {
                string shortCodeDes = string.Empty;
                int customCodeId = objCache.GetCodeId(customTaskType, "CUSTOM_TASK_TYPE");
                objCache.GetCodeInfo(customCodeId, ref customTaskType, ref shortCodeDes, userLogin.objUser.NlsCode);
                customTask.Desc = shortCodeDes;
                customTask.Id = customCodeId;
                customTask.ShortCode = customTaskType;
            }

            return customTask;
        }

        private void Add1099Fields(RM1099 rM1099, StringBuilder sXml)
        {
            sXml.AppendFormat("<RollUp_Payments>{0}</RollUp_Payments>", rM1099.RollUpPayments ? 1 : 0);
            sXml.AppendFormat("<Ignore_TaxID_Errors>{0}</Ignore_TaxID_Errors>", rM1099.IgnoreTaxIDErrors ? 1 : 0);
            sXml.AppendFormat("<Check_RM1099_Flag>{0}</Check_RM1099_Flag>", rM1099.CheckRM1099Flag ? 1 : 0);
            sXml.AppendFormat("<Include_EID_In_Payee_File>{0}</Include_EID_In_Payee_File>", rM1099.IncludeEIDInPayeeFile ? 1 : 0);
            sXml.AppendFormat("<ExportAllPymts>{0}</ExportAllPymts>", rM1099.ExportAllPymts ? 1 : 0);
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.TransactionType) ? "<Transaction_Type/>" : $"<Transaction_Type>{rM1099.TransactionType}</Transaction_Type>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.ReserveType) ? "<Reserve_Type/>" : $"<Reserve_Type>{rM1099.ReserveType}</Reserve_Type>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.LineOfBusiness) ? "<Line_Of_Business/>" : $"<Line_Of_Business>{rM1099.LineOfBusiness}</Line_Of_Business>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.TransactionTypeBox13) ? "<Transaction_Type_Box13/>" : $"<Transaction_Type_Box13>{rM1099.TransactionTypeBox13}</Transaction_Type_Box13>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.TransactionTypeBox14) ? "<Transaction_Type_Box14/>" : $"<Transaction_Type_Box14>{rM1099.TransactionTypeBox14}</Transaction_Type_Box14>");
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.MedicalReserveTypeBox6) ? "<Medical_Reserve_Type_Box6/>" : $"<Medical_Reserve_Type_Box6>{rM1099.MedicalReserveTypeBox6}</Medical_Reserve_Type_Box6>");
            sXml.AppendFormat("<Use_Double_Quotes>{0}</Use_Double_Quotes>", rM1099.UseDoubleQuotes ? 1 : 0);
            sXml.AppendFormat("<Monthly_Extract>{0}</Monthly_Extract>", rM1099.MonthlyExtract ? 1 : 0);
            sXml.AppendFormat("<Weekly_Extract>{0}</Weekly_Extract>", rM1099.WeeklyExtract ? 1 : 0);
            sXml.AppendFormat(string.IsNullOrEmpty(rM1099.ExcludeTransactionType) ? "<Exclude_Transaction_Type/>" : $"<Exclude_Transaction_Type>{rM1099.ExcludeTransactionType}</Exclude_Transaction_Type>");
        }
    }
}
