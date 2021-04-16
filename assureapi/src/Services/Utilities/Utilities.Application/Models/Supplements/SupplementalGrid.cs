// <copyright file="SupplementalGrid.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SupplementalGrid.
    /// </summary>
    public class SupplementalGrid
    {

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public CodesList Embedded { get; set; }

        /// <summary>
        /// Gets or sets MinimumColumns.
        /// </summary>
        public int MinimumColumns { get; set; }
		
		/// <summary>
        /// Gets or sets MaximumColumns.
        /// </summary>
        public int MaximumColumns { get; set; }
    }
    public class LookupCodeList
    {
        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public CodesList Embedded { get; set; }
    }

    /// <summary>
    /// Codes List.
    /// </summary>
    public class CodesList
    {
        /// <summary>
        /// Gets or sets Codes.
        /// </summary>
        public List<CodeType> Codes { get; set; }
    }
}
