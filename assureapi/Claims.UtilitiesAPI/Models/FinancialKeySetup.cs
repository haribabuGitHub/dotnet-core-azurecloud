// <copyright file="FinancialKeySetup.cs" company="FinancialKeySetup">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models
{
    /// <summary>
    /// Financial Key Setup.
    /// </summary>
    public class FinancialKeySetup : ViewModel
    {
        /// <summary>
        /// Gets or sets description.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets description.
        /// </summary>
        public int PolicySystemId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UsePolicyLOBFilter.
        /// </summary>
        public bool UsePolicyLOBFilter { get; set; }

        /// <summary>
        /// Gets or sets a value of Selected Lob.
        /// </summary>
        /// <value>
        ///   The Selected Lob value.
        /// </value>
        public int SelectedLob { get; set; }

        /// <summary>
        /// Gets or sets a value of Selected Policy Lob.
        /// </summary>
        /// <value>
        ///   The Selected Policy Lob value.
        /// </value>
        public int SelectedPolicyLob { get; set; }

        /// <summary>
        /// Gets or sets a value of SelectedClaimType.
        /// </summary>
        /// <value>
        ///   The Selected Claim Type value.
        /// </value>
        public int SelectedClaimType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseClaimaint.
        /// </summary>
        /// <value>
        ///   The Use Claimaint value.
        /// </value>
        public bool UseClaimaint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseReserveType.
        /// </summary>
        /// <value>
        ///   The Use Reserve Type value.
        /// </value>
        public bool UseReserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseSubReserveType.
        /// </summary>
        /// <value>
        ///   The Use SubReserve Type value.
        /// </value>
        public bool UseSubreserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UsePolicyCoverage.
        /// </summary>
        /// <value>
        ///   The Use Policy Coverage value.
        /// </value>
        public bool UsePolicyCoverage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseLossType.
        /// </summary>
        /// <value>
        ///   The Use Loss Type value.
        /// </value>
        public bool UseLossType { get; set; }
    }
}