// <copyright file="FinancialKeyModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.UtilitiesAPI.Models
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
        /// Gets or sets a value of Selected Lob.
        /// </summary>
        /// <value>
        ///   The Selected Lob value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/GetData/SelectedLOB")]
        public string SelectedLob { get; set; }

        /// <summary>
        /// Gets or sets a value of Policy Lob List.
        /// </summary>
        /// <value>
        ///   The Policy Lob List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/LoadFinancialKey/GetClaimTypes", RowNodeName = "ClaimTypeData")]
        public List<Dictionary<string, object>> ClaimTypesList { get; set; }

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
    }
}