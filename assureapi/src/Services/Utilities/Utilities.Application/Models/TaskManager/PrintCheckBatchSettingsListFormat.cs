// <copyright company="DXC" file="PrintCheckBatchSettingsList.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// PrintCheckBatchSettingsListFormat model class.
    /// </summary>
    public class PrintCheckBatchSettingsListFormat
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintCheckBatchSettingsListFormat"/> class.
        /// </summary>
        public PrintCheckBatchSettingsListFormat()
        {
            this.DistributionTypeList = new List<DistributionType>();
            this.AccountList = new List<AccountList>();
            this.StockList = new List<StockList>();
            this.OrderFieldList = new List<ListData>();
            this.OrgHierarchyLevelList = new List<ListData>();
            this.PostCheckReportList = new List<ListData>();
            this.IncludeCombinedPayments = default(bool);
            this.IncludeAutoPayments = default(bool);
            this.HashKeyValue = string.Empty;
        }

        /// <summary>
        /// Gets or sets the hash key value.
        /// </summary>
        /// <value>
        /// The hash key value.
        /// </value>
        public string HashKeyValue { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [include combined payments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include combined payments]; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeCombinedPayments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [include automatic payments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include automatic payments]; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeAutoPayments { get; set; }

        /// <summary>
        /// Gets or sets the type of the distribution.
        /// </summary>
        /// <value>
        /// The type of the distribution.
        /// </value>
        public List<DistributionType> DistributionTypeList { get; set; }

        /// <summary>
        /// Gets or sets the account list.
        /// </summary>
        /// <value>
        /// The account list.
        /// </value>
        public List<AccountList> AccountList { get; set; }

        /// <summary>
        /// Gets or sets the stock list.
        /// </summary>
        /// <value>
        /// The stock list.
        /// </value>
        public List<StockList> StockList { get; set; }

        /// <summary>
        /// Gets or sets the order field list.
        /// </summary>
        /// <value>
        /// The order field list.
        /// </value>
        public List<ListData> OrderFieldList { get; set; }

        /// <summary>
        /// Gets or sets the org hierarchy level list.
        /// </summary>
        /// <value>
        /// The org hierarchy level list.
        /// </value>
        public List<ListData> OrgHierarchyLevelList { get; set; }

        /// <summary>
        /// Gets or sets the post check report list.
        /// </summary>
        /// <value>
        /// The post check report list.
        /// </value>
        public List<ListData> PostCheckReportList { get; set; }
    }
}
