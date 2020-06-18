//-----------------------------------------------------------------------
// <copyright file="CustomizeUsers.cs" company="CSC">
//     Copyright (c) Computer Science Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace ClaimsCodesAPI.Models
{
    using Claims.Model;
    using LookUpAPI.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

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
        /// The _links
        /// </summary>
        [JsonPropertyName("_links")]
        public List<PageNavigationLinks> Links { get; set; }


        /// <summary>
        /// The _embedded
        /// </summary>

        [JsonPropertyName("_embedded")] 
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

    public class CodesList
    {
        public List<CodeType> Codes { get; set; }
    }

}