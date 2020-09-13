// <copyright file="LookupCodeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// LookupCodeList class.
    /// </summary>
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