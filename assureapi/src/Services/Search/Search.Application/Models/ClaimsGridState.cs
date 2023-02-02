// <copyright file="ClaimsGridState.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Application.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// The grid state class.
    /// </summary>
    public class ClaimsGridState
    {
        /// <summary>
        /// Gets or sets the column list.
        /// </summary>
        [JsonProperty("columns")]
        public List<ClaimsGridColumns> Columns { get; set; }
    }
}
