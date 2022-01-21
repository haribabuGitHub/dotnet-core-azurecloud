// <copyright file="PrintSettings.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// PrintSettings class.
    /// </summary>
    public class PrintSettings
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintSettings"/> class.
        /// </summary>
        public PrintSettings()
        {
            this.Account = string.Empty;
            this.AccountId = string.Empty;
            this.CheckStock = string.Empty;
            this.StockId = string.Empty;
            this.Organisation = string.Empty;
            this.OrganisationId = string.Empty;
            this.Order = string.Empty;
            this.CombinedPayment = string.Empty;
            this.DistributionType = string.Empty;
            this.DistributionTypeId = string.Empty;
            this.AutoPayment = string.Empty;
            this.ReportType = string.Empty;
        }

        /// <summary>
        /// Gets or sets the account.
        /// </summary>
        /// <value>
        /// The account.
        /// </value>
        public string Account { get; set; }

        /// <summary>
        /// Gets or sets the account identifier.
        /// </summary>
        /// <value>
        /// The account identifier.
        /// </value>
        public string AccountId { get; set; }

        /// <summary>
        /// Gets or sets the check stock.
        /// </summary>
        /// <value>
        /// The check stock.
        /// </value>
        public string CheckStock { get; set; }

        /// <summary>
        /// Gets or sets the stock identifier.
        /// </summary>
        /// <value>
        /// The stock identifier.
        /// </value>
        public string StockId { get; set; }

        /// <summary>
        /// Gets or sets the organisation.
        /// </summary>
        /// <value>
        /// The organisation.
        /// </value>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the organisation identifier.
        /// </summary>
        /// <value>
        /// The organisation identifier.
        /// </value>
        public string OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the order.
        /// </summary>
        /// <value>
        /// The order.
        /// </value>
        public string Order { get; set; }

        /// <summary>
        /// Gets or sets the combined payment.
        /// </summary>
        /// <value>
        /// The combined payment.
        /// </value>
        public string CombinedPayment { get; set; }

        /// <summary>
        /// Gets or sets the type of the distribution.
        /// </summary>
        /// <value>
        /// The type of the distribution.
        /// </value>
        public string DistributionType { get; set; }

        /// <summary>
        /// Gets or sets the distribution type identifier.
        /// </summary>
        /// <value>
        /// The distribution type identifier.
        /// </value>
        public string DistributionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the automatic payment.
        /// </summary>
        /// <value>
        /// The automatic payment.
        /// </value>
        public string AutoPayment { get; set; }

        /// <summary>
        /// Gets or sets the type of the report.
        /// </summary>
        /// <value>
        /// The type of the report.
        /// </value>
        public string ReportType { get; set; }
    }
}
