// <copyright file="RM1099.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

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
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets Fiscal year.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FiscalYear { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date From.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string DateFrom { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date To.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string DateTo { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets payee File.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string PayeeFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets payer file.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string PayerFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Data File.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string DataFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets log File.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string LogFile { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Payers To Export.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string PayersToExport { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string BankAccounts { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExportPrintedPaymentsOnly { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExportPaymentsWithoutClaim { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExcludePaymentsToOrgHier { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExcludePaymentsToClaimants { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExcludeDeletedEntities { get; set; }

        /// <summary>
        /// Gets or sets Total paid.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ExportPayeesWithTotalPaid { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool RollUpPayments { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool IgnoreTaxIDErrors { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool CheckRM1099Flag { get; set; }

        /// <summary>
        /// Gets or sets Source Id
        [OptionsetPropertyAttribute]
        public bool IncludeEIDInPayeeFile { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExportAllPymts { get; set; }

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Transaction Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Reserve Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ReserveType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Line Of Business.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string LineOfBusiness { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Transaction Type Box13.
        /// </summary>
  
        [OptionsetPropertyAttribute]
        public string TransactionTypeBox13 { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Transaction Type Box14.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string TransactionTypeBox14 { get; set; } = string.Empty;

        [JsonIgnore]
        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string MedicalReserveTypeBox6 { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool UseDoubleQuotes { get; set; }

        [OptionsetPropertyAttribute]
        public bool MonthlyExtract { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool WeeklyExtract { get; set; }

        /// <summary>
        /// Gets or sets Exclude Transaction Type Box.
        /// </summary>
        [JsonIgnore]
        [OptionsetPropertyAttribute]
        public string ExcludeTransactionType { get; set; } = string.Empty;

        [OptionsetPropertyAttribute]
        public Models.Options Options { get; set; } = new Models.Options();

        [OptionsetPropertyAttribute]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool DateRange { get; set; }

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> PayersToExportA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Bank Accounts.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> BankAccountsA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Transaction Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> TransactionTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Reserve Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> ReserveTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Line Of Business.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> LineOfBusinessA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Transaction Type Box13.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> TransactionTypeBox13A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Transaction Type Box14.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> TransactionTypeBox14A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> MedicalReserveTypeBox6A { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Exclude Transaction Type Box.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> ExcludeTransactionTypeBox { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets account name List.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> AccountNameList { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets specific bank check box.
        /// </summary>
        [OptionsetPropertyAttribute]

        public bool SpecifcBankAcCheckbox { get; set; }

        /// <summary>
        /// Gets or sets Transaction Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string Box6EntityCategory { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Transaction Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string Box6PeopleType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Transaction Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string Box6EntityType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> Box6EntityCategoryA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> Box6PeopleTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or sets Medical Reserve Type Box6.
        /// </summary>
        [OptionsetPropertyAttribute]

        public List<Codes> Box6EntityTypeA { get; set; } = new List<Codes>();

        /// <summary>
        /// IsEntityRole
        /// </summary>
        public bool IsEntityRole { get; set; }
    }
}