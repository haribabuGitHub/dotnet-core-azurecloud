// <copyright file="SearchResult.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SearchResults Class.
    /// </summary>
    public class SearchResult
    {
        /// <summary>
        /// Gets or sets SearchResults.
        /// </summary>
        [JsonProperty("_embedded")]
        public Results SearchResults { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
