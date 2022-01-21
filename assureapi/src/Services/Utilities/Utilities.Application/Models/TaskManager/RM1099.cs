// <copyright file="RM1099.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Ten99 Model Class for Incoming Request.
    /// </summary>
    public class RM1099 : OptionSetCommonModel
    {
        public RM1099()
        {
            this.TaskManager = new TaskManagers();
        }

        /// <summary>
        /// TaskManager.
        /// </summary>
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets Fiscal year.
        /// </summary>
        [XmlElement("Fiscal_Year")]
        public string FiscalYear { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date From.
        /// </summary>
        [XmlElement("Date_From")]
        public string DateFrom { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date To.
        /// </summary>
        [XmlElement("Date_To")]
        public string DateTo { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets payee File.
        /// </summary>
        [XmlElement("Payee_File")]
        public string PayeeFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets payer file.
        /// </summary>
        [XmlElement("Payer_File")]
        public string PayerFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Data File.
        /// </summary>
        [XmlElement("Data_File")]
        public string DataFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets log File.
        /// </summary>
        [XmlElement("Log_File")]
        public string LogFile { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Payers To Export.
        /// </summary>
        [XmlElement("Payers_To_Export")]
        public string PayersToExport { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlElement("Bank_Accounts")]
        public string BankAccounts { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Export_Printed_Payments_Only")]
        public bool ExportPrintedPaymentsOnly { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Export_Payments_Without_Claim")]
        public bool ExportPaymentsWithoutClaim { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Exclude_Payments_To_OrgHier")]
        public bool ExcludePaymentsToOrgHier { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Exclude_Payments_To_Claimants")]
        public bool ExcludePaymentsToClaimants { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Exclude_Deleted_Entities")]
        public bool ExcludeDeletedEntities { get; set; }

        /// <summary>
        /// Gets or sets Total paid.
        /// </summary>
        [XmlElement("Export_Payees_With_TotalPaid")]
        public string ExportPayeesWithTotalPaid { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("RollUp_Payments")]
        public bool RollUpPayments { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Ignore_TaxID_Errors")]
        public bool IgnoreTaxIDErrors { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Check_RM1099_Flag")]
        public bool CheckRM1099Flag { get; set; }

        /// <summary>
        /// Gets or sets Source Id
        [XmlElement("Include_EID_In_Payee_File")]
        public bool IncludeEIDInPayeeFile { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("ExportAllPymts")]
        public bool ExportAllPymts { get; set; }

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Transaction Type.
        /// </summary>
        [XmlElement("Transaction_Type")]
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Reserve Type.
        /// </summary>
        [XmlElement("Reserve_Type")]
        public string ReserveType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Line Of Business.
        /// </summary>
        [XmlElement("Line_Of_Business")]
        public string LineOfBusiness { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Transaction Type Box13.
        /// </summary>
        [XmlElement("Transaction_Type_Box13")]
        public string TransactionTypeBox13 { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Transaction Type Box14.
        /// </summary>
        [XmlElement("Transaction_Type_Box14")]
        public string TransactionTypeBox14 { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [XmlElement("Medical_Reserve_Type_Box6")]
        public string MedicalReserveTypeBox6 { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Use_Double_Quotes")]
        public bool UseDoubleQuotes { get; set; }

        [XmlElement("Monthly_Extract")]
        public bool MonthlyExtract { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlElement("Weekly_Extract")]
        public bool WeeklyExtract { get; set; }

        /// <summary>
        /// Gets or sets Exclude Transaction Type Box.
        /// </summary>
        [JsonIgnore]
        [XmlElement("Exclude_Transaction_Type")]
        public string ExcludeTransactionType { get; set; } = string.Empty;

        [XmlIgnore]
        [JsonProperty("_options")]
        public Models.Options Options { get; set; } = new Models.Options();

        [XmlIgnore]
        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [XmlIgnore]
        public bool DateRange { get; set; }

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlIgnore]
        public List<Codes> PayersToExportA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [XmlIgnore]
        public List<string> BankAccountsA { get; set; }

        /// <summary>
        /// Gets or sets Transaction Type.
        /// </summary>
        [XmlIgnore]
        public List<Codes> TransactionTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Reserve Type.
        /// </summary>
        [XmlIgnore]
        public List<Codes> ReserveTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Line Of Business.
        /// </summary>
        [XmlIgnore]
        public List<Codes> LineOfBusinessA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Transaction Type Box13.
        /// </summary>
        [XmlIgnore]
        public List<Codes> TransactionTypeBox13A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Transaction Type Box14.
        /// </summary>
        [XmlIgnore]
        public List<Codes> TransactionTypeBox14A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [XmlIgnore]
        public List<Codes> MedicalReserveTypeBox6A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Exclude Transaction Type Box.
        /// </summary>
        [XmlIgnore]
        public List<Codes> ExcludeTransactionTypeBox { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets account name List.
        /// </summary>
        [XmlIgnore]
        public List<Codes> AccountNameList { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets specific bank check box.
        /// </summary>
        [XmlIgnore]
        public bool SpecifcBankAcCheckbox { get; set; }
    }

    public enum MethodType {
        GET,
        POST,
        PATCH,
        PUT,
        DELETE
    }
}