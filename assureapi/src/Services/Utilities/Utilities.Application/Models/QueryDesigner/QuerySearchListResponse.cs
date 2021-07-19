// <copyright file="QuerySearchListResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using Newtonsoft.Json;

    /// <summary>
    /// QuerySearchListResponse.
    /// </summary>
    public class QuerySearchListResponse
    {

        /// <summary>
        /// Gets or sets Embedded SearchView List.
        /// </summary>
        [JsonProperty("_embedded")]
        public SearchView Embedded { get; set; }


        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

       
    }
}
