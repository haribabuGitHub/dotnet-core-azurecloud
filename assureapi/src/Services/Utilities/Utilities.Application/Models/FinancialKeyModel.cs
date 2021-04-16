// <copyright file="FinancialKeyModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Financial Controls Model.
    /// </summary>
    public class FinancialKeyModel : ViewModel
    {
        /// <summary>
        /// Gets or sets a value of Lob List.
        /// </summary>
        /// <value>
        ///   The Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/GetLOBs", RowNodeName = "LOBData")]
        public List<Dictionary<string, string>> LobList { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/GetPolicyLOBs", RowNodeName = "PolicyLOBData")]
        public List<Dictionary<string, string>> PolicyLobList { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/GetClaimTypes", RowNodeName = "ClaimTypeData")]
        public List<Dictionary<string, string>> ClaimTypesList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Use Policy LOB Filter.
        /// </summary>
        /// <value>
        ///   The Use Policy LOB Filter value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/UsePolicyLOBFilter")]
        public bool UsePolicyLOBFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Default Key Defined.
        /// </summary>
        /// <value>
        ///   The Default Key Defined value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/DefaultKeyDefined")]
        public bool DefaultKeyDefined { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Use PSI.
        /// </summary>
        /// <value>
        ///   The Use PSI value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/UsePSI")]
        public bool UsePSI { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets a value of Use PSI.
        /// </summary>
        /// <value>
        ///   The Use PSI value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/MakeKeysReadonly")]
        public bool MakeKeysReadonly { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseClaimaint.
        /// </summary>
        /// <value>
        ///   The Use Claimaint value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/FinancialKey/UseClaimant")]
        public bool UseClaimaint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseReserveType.
        /// </summary>
        /// <value>
        ///   The Use Reserve Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/FinancialKey/UseRsvType")]
        public bool UseReserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseSubReserveType.
        /// </summary>
        /// <value>
        ///   The Use SubReserve Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/FinancialKey/UseRsvSubType")]
        public bool UseSubreserveType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UsePolicyCoverage.
        /// </summary>
        /// <value>
        ///   The Use Policy Coverage value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/FinancialKey/UseCoverage")]
        public bool UsePolicyCoverage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to UseLossType.
        /// </summary>
        /// <value>
        ///   The Use Loss Type value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/FinancialKey/UseLossType")]
        public bool UseLossType { get; set; }
    }
}