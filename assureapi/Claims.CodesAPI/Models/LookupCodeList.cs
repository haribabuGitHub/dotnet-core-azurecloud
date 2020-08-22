// <copyright file="LookupCodeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// LookupCodeList class.
    /// </summary>
    public class LookupCodeList
    {
        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the Total.
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public PageNavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>

        [JsonProperty("_embedded")]
        public CodesList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the Current Page Number.
        /// </summary>
        public int CurrentPageNumber { get; set; }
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