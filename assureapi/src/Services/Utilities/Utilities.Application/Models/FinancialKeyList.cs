// <copyright file="FinancialKeyList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Financial Key List.
    /// </summary>
    public class FinancialKeyList
    {
        /// <summary>
        /// Gets or sets a value Financial Key List.
        /// </summary>
        /// <value>
        ///   The Financial Key List value.
        /// </value>
        public List<Dictionary<string, object>> FinancialKeys { get; set; }
    }
}
