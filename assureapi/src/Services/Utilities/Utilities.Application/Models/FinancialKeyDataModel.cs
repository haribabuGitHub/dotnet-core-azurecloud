// <copyright file="FinancialKeyDataModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Financial Key Setup.
    /// </summary>
    public class FinancialKeyDataModel : ViewModel
    {
        /// <summary>
        /// Gets or sets a value Financial Key List.
        /// </summary>
        /// <value>
        ///   The Financial Key List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/FinancialKeyList", RowNodeName = "option")]
        public List<Dictionary<string, object>> FinancialKeys { get; set; }

        /// <summary>
        /// Gets or sets a value Financial Key Head List.
        /// </summary>
        /// <value>
        ///   The Financial Key Head List value.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/FinancialKeyList/listhead", RowNodeName = "header")]
        [JsonIgnore]
        public List<Dictionary<string, object>> FinancialKeyHeadList { get; set; }
    }
}
