// <copyright file="Ten99Helper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Ten99Helper.
    /// </summary>
    public class Ten99Helper
    {
        /// <summary>
        /// Gets or sets Bank Account.
        /// </summary>
        /// <param name="userlogin">The user login details.</param>
        /// <param name="entiyId">The entity id details.</param>
        /// <returns>The list of bank account.</returns>
        public List<Codes> GetBankAccounts(UserLogin userlogin, List<int> entiyId)
        {
            List<Codes> accountNameList = new List<Codes>();
            foreach (int item in entiyId)
            {
                string sql = "select ACCOUNT_NAME ,ACCOUNT_ID  from ACCOUNT where OWNER_EID = " + item;
                using DbReader reader = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                while (reader.Read())
                {
                    Codes objAccFields = new Codes
                    {
                        Desc = Convert.ToString(reader.GetValue("ACCOUNT_NAME")),
                        Id = Convert.ToInt32(reader.GetValue("ACCOUNT_ID")),
                    };
                    accountNameList.Add(objAccFields);
                }
            }

            return accountNameList;
        }

        /// <summary>
        /// Gets or sets save data.
        /// </summary>
        /// <param name="objRequest">The request.</param>
        public void ProcessSavedata(ref RM1099 objRequest)
        {
            if (objRequest.RollUpPayments && !string.IsNullOrEmpty(objRequest.ExportPayeesWithTotalPaid))
            {
                objRequest.ExportPayeesWithTotalPaid = '$' + objRequest.ExportPayeesWithTotalPaid.ToString();
            }

            this.SetBankAccount(objRequest);
            this.SetPayersToExport(objRequest);
            this.Set1099Data(objRequest);
            this.SetReserve(objRequest);
            this.SetTransactionType(objRequest);

            objRequest.TransactionTypeBox14 = string.Empty;
            if (objRequest.TransactionTypeBox14A != null)
            {
                foreach (var items in objRequest.TransactionTypeBox14A)
                {
                    objRequest.TransactionTypeBox14 = !string.IsNullOrEmpty(objRequest.TransactionTypeBox14) ? $"{objRequest.TransactionTypeBox14},{items.Id}" : items.Id.ToString();
                }
            }

            objRequest.ExcludeTransactionType = string.Empty;
            if (objRequest.ExcludeTransactionTypeBox != null)
            {
                foreach (var items in objRequest.ExcludeTransactionTypeBox)
                {
                    if (!string.IsNullOrEmpty(objRequest.ExcludeTransactionType))
                    {
                        objRequest.ExcludeTransactionType = $"{objRequest.ExcludeTransactionType},{items.Id}";
                    }
                    else
                    {
                        objRequest.ExcludeTransactionType = items.Id.ToString();
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets xml data.
        /// </summary>
        /// <param name="objRequest">The request.</param>
        /// <param name="doc">The document.</param>
        /// <param name="userlogin">The login details.</param>
        /// <param name="url">the url.</param>
        /// <param name="configuration">the configuration.</param>
        /// <param name="isHttps">ishttps.</param>
        public void GetXMLData(ref RM1099 objRequest, XmlDocument doc, UserLogin userlogin, IUrlHelper url, IConfiguration configuration, bool isHttps)
        {
            _ = new LOBModel();
            if (objRequest.RollUpPayments && !string.IsNullOrEmpty(objRequest.ExportPayeesWithTotalPaid))
            {
                objRequest.ExportPayeesWithTotalPaid = objRequest.ExportPayeesWithTotalPaid.Replace(@"$", string.Empty);
            }

            if (!string.IsNullOrEmpty(objRequest.FiscalYear))
            {
                objRequest.DateRange = false;
            }

            if (objRequest.MonthlyExtract)
            {
                objRequest.WeeklyExtract = false;
                objRequest.DateRange = false;
            }

            if (objRequest.WeeklyExtract)
            {
                objRequest.MonthlyExtract = false;
                objRequest.DateRange = false;
            }

            if (objRequest.DateRange)
            {
                if (!string.IsNullOrEmpty(objRequest.DateFrom))
                {
                    objRequest.DateFrom = Conversion.GetDBDateFormat(objRequest.DateFrom, objRequest.DateFormat);
                }

                if (!string.IsNullOrEmpty(objRequest.DateTo))
                {
                    objRequest.DateTo = Conversion.GetDBDateFormat(objRequest.DateTo, objRequest.DateFormat);
                }
            }

            this.SetReserveTypeAndLOB(objRequest, doc, userlogin);
            this.SetTransactionTypeXmlData(objRequest, doc, userlogin);
            this.SetTransactionType14XmlData(objRequest, doc, userlogin);
            this.SetMedicalAndPayersToExport(objRequest, doc, userlogin);
            this.SetBankAccountAndExcludeTransaction(objRequest, doc, userlogin);
        }

        /// <summary>
        /// Get Codes Info.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="id">id.</param>
        /// <returns>Codes.</returns>
        public Codes GetCodesInfo(string connectionString, string id)
        {
            Codes obj = new Codes();
            string sql = "SELECT CT.CODE_DESC,C.SHORT_CODE FROM CODES C INNER JOIN CODES_TEXT CT on C.CODE_ID = CT.CODE_ID WHERE Ct.CODE_ID = " + id;
            using DbReader reader = DbFactory.ExecuteReader(connectionString, sql);
            while (reader.Read())
            {
                obj.Desc = reader.GetValue("CODE_DESC").ToString();
                obj.Desc = obj.Desc.Replace("'", string.Empty);
                obj.ShortCode = reader.GetValue("SHORT_CODE").ToString();
                obj.ShortCode = obj.ShortCode.Replace("'", string.Empty);
                obj.Id = Convert.ToInt32(id);
            }

            return obj;
        }

        /// <summary>
        /// Gets or sets the Entity information.
        /// </summary>
        /// <param name="connectionString">The connection string info.</param>
        /// <param name="id">The Entity Id.</param>
        /// <returns>The object.</returns>
        private Codes GetEntityInfo(string connectionString, string id)
        {
            Codes obj = new Codes();
            string sql = "SELECT LAST_NAME, ABBREVIATION  FROM ENTITY WHERE ENTITY_ID = " + id;
            using DbReader reader = DbFactory.ExecuteReader(connectionString, sql);
            while (reader.Read())
            {
                obj.ShortCode = reader.GetValue("ABBREVIATION").ToString();
                obj.ShortCode = obj.ShortCode.Replace("'", string.Empty);
                obj.Desc = reader.GetValue("LAST_NAME").ToString();
                obj.Desc = obj.Desc.Replace("'", string.Empty);
                obj.Id = Convert.ToInt32(id);
            }

            return obj;
        }

        private void SetReserveTypeAndLOB(RM1099 objRequest, XmlDocument doc, UserLogin userlogin)
        {
            if (doc.SelectSingleNode("//Reserve_Type") != null)
            {
                objRequest.ReserveTypeA = new List<Codes>();
                if (doc.SelectSingleNode("//Reserve_Type").InnerText != null && doc.SelectSingleNode("//Reserve_Type").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Reserve_Type").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        objRequest.ReserveTypeA.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }

            if (doc.SelectSingleNode("//Line_Of_Business") != null)
            {
                objRequest.LineOfBusinessA = new List<Codes>();
                if (doc.SelectSingleNode("//Line_Of_Business").InnerText != null && doc.SelectSingleNode("//Line_Of_Business").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Line_Of_Business").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        objRequest.LineOfBusinessA.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }
        }

        private void SetMedicalAndPayersToExport(RM1099 objRequest, XmlDocument doc, UserLogin userlogin)
        {
            if (doc.SelectSingleNode("//Medical_Reserve_Type_Box6") != null)
            {
                objRequest.MedicalReserveTypeBox6A = new List<Codes>();
                if (doc.SelectSingleNode("//Medical_Reserve_Type_Box6").InnerText != null && doc.SelectSingleNode("//Medical_Reserve_Type_Box6").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Medical_Reserve_Type_Box6").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        objRequest.MedicalReserveTypeBox6A.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }

            if (doc.SelectSingleNode("//Payers_To_Export") != null)
            {
                objRequest.PayersToExportA = new List<Codes>();
                if (doc.SelectSingleNode("//Payers_To_Export").InnerText != null && doc.SelectSingleNode("//Payers_To_Export").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Payers_To_Export").InnerText.Split(',');
                    List<int> entityIDLst = new List<int>();
                    foreach (string item in type)
                    {
                        entityIDLst.Add(Convert.ToInt32(item));
                        objRequest.PayersToExportA.Add(this.GetEntityInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }

                    objRequest.AccountNameList = this.GetBankAccounts(userlogin, entityIDLst);
                }
            }
        }

        private void SetBankAccountAndExcludeTransaction(RM1099 objRequest, XmlDocument doc, UserLogin userlogin)
        {
            if (doc.SelectSingleNode("//Bank_Accounts") != null)
            {
                objRequest.BankAccountsA = new List<string>();
                if (doc.SelectSingleNode("//Bank_Accounts").InnerText != null && doc.SelectSingleNode("//Bank_Accounts").InnerText != string.Empty)
                {
                    objRequest.SpecifcBankAcCheckbox = true;
                    string[] type = doc.SelectSingleNode("//Bank_Accounts").InnerText.Split(',');
                    foreach (string item in type)
                    {
                        objRequest.BankAccountsA.Add(this.GetAccountNameInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }

            if (doc.SelectSingleNode("//Exclude_Transaction_Type") != null)
            {
                objRequest.ExcludeTransactionTypeBox = new List<Codes>();
                if (doc.SelectSingleNode("//Exclude_Transaction_Type").InnerText != null && doc.SelectSingleNode("//Exclude_Transaction_Type").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Exclude_Transaction_Type").InnerText.Split(',');
                    foreach (string item in type)
                    {
                        objRequest.ExcludeTransactionTypeBox.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }
        }

        private void SetTransactionType14XmlData(RM1099 objRequest, XmlDocument doc, UserLogin userlogin)
        {
            if (doc.SelectSingleNode("//Transaction_Type_Box14") != null)
            {
                objRequest.TransactionTypeBox14A = new List<Codes>();
                if (doc.SelectSingleNode("//Transaction_Type_Box14").InnerText != null && doc.SelectSingleNode("//Transaction_Type_Box14").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Transaction_Type_Box14").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        objRequest.TransactionTypeBox14A.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }
        }

        private void SetTransactionTypeXmlData(RM1099 objRequest, XmlDocument doc, UserLogin userlogin)
        {
            if (doc.SelectSingleNode("//Transaction_Type") != null)
            {
                objRequest.TransactionTypeA = new List<Codes>();
                if (doc.SelectSingleNode("//Transaction_Type").InnerText != null && doc.SelectSingleNode("//Transaction_Type").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Transaction_Type").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        Codes obj = this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item);
                        objRequest.TransactionTypeA.Add(obj);
                    }
                }
            }

            if (doc.SelectSingleNode("//Transaction_Type_Box13") != null)
            {
                objRequest.TransactionTypeBox13A = new List<Codes>();
                if (doc.SelectSingleNode("//Transaction_Type_Box13").InnerText != null && doc.SelectSingleNode("//Transaction_Type_Box13").InnerText != string.Empty)
                {
                    string[] type = doc.SelectSingleNode("//Transaction_Type_Box13").InnerText.Split(',');

                    foreach (string item in type)
                    {
                        objRequest.TransactionTypeBox13A.Add(this.GetCodesInfo(userlogin.objRiskmasterDatabase.ConnectionString, item));
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets Account Names.
        /// </summary>
        /// <param name="connectionString">The connection string info.</param>
        /// <param name="id">The Account ID.</param>
        /// <returns>The Account Name.</returns>
        private string GetAccountNameInfo(string connectionString, string id)
        {
            string sql = "SELECT ACCOUNT_NAME FROM ACCOUNT WHERE ACCOUNT_ID = " + id;
            string accountName = (string)DbFactory.ExecuteScalar(connectionString, sql);
            return accountName;
        }

        private void SetBankAccount(RM1099 objRequest)
        {
            objRequest.BankAccounts = string.Empty;
            if (objRequest.BankAccountsA != null)
            {
                foreach (var items in objRequest.AccountNameList)
                {
                    foreach (var items2 in objRequest.BankAccountsA)
                    {
                        if (items.Desc == items2)
                        {
                            objRequest.BankAccounts = !string.IsNullOrEmpty(objRequest.BankAccounts) ? $"{objRequest.BankAccounts},{items.Id}" : items.Id.ToString();
                        }
                    }
                }
            }
        }

        private void SetPayersToExport(RM1099 objRequest)
        {
            objRequest.PayersToExport = string.Empty;
            if (objRequest.PayersToExportA != null)
            {
                foreach (var items in objRequest.PayersToExportA)
                {
                    if (!string.IsNullOrEmpty(objRequest.PayersToExport))
                    {
                        objRequest.PayersToExport = $"{objRequest.PayersToExport},{items.Id}";
                    }
                    else
                    {
                        objRequest.PayersToExport = items.Id.ToString();
                    }
                }
            }
        }

        private void SetReserve(RM1099 objRequest)
        {
            objRequest.ReserveType = string.Empty;
            if (objRequest.ReserveTypeA != null)
            {
                foreach (var items in objRequest.ReserveTypeA)
                {
                    if (!string.IsNullOrEmpty(objRequest.ReserveType))
                    {
                        objRequest.ReserveType = $"{objRequest.ReserveType},{items.Id}";
                    }
                    else
                    {
                        objRequest.ReserveType = items.Id.ToString();
                    }
                }
            }

            objRequest.MedicalReserveTypeBox6 = string.Empty;
            if (objRequest.MedicalReserveTypeBox6A != null)
            {
                foreach (var items in objRequest.MedicalReserveTypeBox6A)
                {
                    if (!string.IsNullOrEmpty(objRequest.MedicalReserveTypeBox6))
                    {
                        objRequest.MedicalReserveTypeBox6 = $"{objRequest.MedicalReserveTypeBox6},{items.Id}";
                    }
                    else
                    {
                        objRequest.MedicalReserveTypeBox6 = items.Id.ToString();
                    }
                }
            }
        }

        private void SetTransactionType(RM1099 objRequest)
        {
            objRequest.TransactionType = string.Empty;
            if (objRequest.TransactionTypeA != null)
            {
                foreach (var items in objRequest.TransactionTypeA)
                {
                    if (!string.IsNullOrEmpty(objRequest.TransactionType))
                    {
                        objRequest.TransactionType = $"{objRequest.TransactionType},{items.Id}";
                    }
                    else
                    {
                        objRequest.TransactionType = items.Id.ToString();
                    }
                }
            }

            objRequest.TransactionTypeBox13 = string.Empty;
            if (objRequest.TransactionTypeBox13A != null)
            {
                foreach (var items in objRequest.TransactionTypeBox13A)
                {
                    if (!string.IsNullOrEmpty(objRequest.TransactionTypeBox13))
                    {
                        objRequest.TransactionTypeBox13 = $"{objRequest.TransactionTypeBox13},{items.Id}";
                    }
                    else
                    {
                        objRequest.TransactionTypeBox13 = items.Id.ToString();
                    }
                }
            }
        }

        private void Set1099Data(RM1099 objRequest)
        {
            if (!string.IsNullOrEmpty(objRequest.FiscalYear))
            {
                objRequest.DateFrom = objRequest.FiscalYear + "0101";
                objRequest.DateTo = objRequest.FiscalYear + "1231";
            }

            if (objRequest.MonthlyExtract && !objRequest.WeeklyExtract)
            {
                var today = DateTime.Today;
                var month = new DateTime(today.Year, today.Month, 1);
                DateTime startDate = month.AddMonths(-1);
                DateTime endDate = month.AddDays(-1);
                objRequest.DateFrom = startDate.ToString("yyyyMMdd");
                objRequest.DateTo = endDate.ToString("yyyyMMdd");
            }

            if (objRequest.WeeklyExtract && !objRequest.MonthlyExtract)
            {
                DateTime date = DateTime.Now.AddDays(-7);
                while (date.DayOfWeek != DayOfWeek.Monday)
                {
                    date = date.AddDays(-1);
                }

                DateTime startDate = date;
                DateTime endDate = date.AddDays(6);
                objRequest.DateFrom = startDate.ToString("yyyyMMdd");
                objRequest.DateTo = endDate.ToString("yyyyMMdd");
            }

            objRequest.LineOfBusiness = string.Empty;
            if (objRequest.LineOfBusinessA != null)
            {
                foreach (var items in objRequest.LineOfBusinessA)
                {
                    if (!string.IsNullOrEmpty(objRequest.LineOfBusiness))
                    {
                        objRequest.LineOfBusiness = $"{objRequest.LineOfBusiness},{items.Id}";
                    }
                    else
                    {
                        objRequest.LineOfBusiness = items.Id.ToString();
                    }
                }
            }
        }
    }
}
