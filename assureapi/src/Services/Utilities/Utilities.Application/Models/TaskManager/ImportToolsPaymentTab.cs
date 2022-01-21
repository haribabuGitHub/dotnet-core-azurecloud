// <copyright file="ImportToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;

    /// <summary>
    /// ImportToolsPaymentTab
    /// </summary>
    public class ImportToolsPaymentTab
    {
        /// <summary>
        /// Gets or sets the bank account.
        /// </summary>
        /// <value>
        /// The bank account.
        /// </value>
        public Codes BankAccount { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [bypass supervisory approval].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [bypass supervisory approval]; otherwise, <c>false</c>.
        /// </value>
        public bool BypassSupervisoryApproval { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [allow duplicate payments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [allow duplicate payments]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowDuplicatePayments { get; set; }


        /// <summary>
        /// Gets or sets the match claimant by.
        /// </summary>
        /// <value>
        /// The match claimant by.
        /// </value>
        public string MatchClaimantBy { get; set; }
    }
}