// <copyright file="ListResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// ListResponse.
    /// </summary>
    /// <typeparam name="T">Generic Type.</typeparam>
    public class ListResponse<T>
        where T : class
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
        public T Embedded { get; set; }

        /// <summary>
        /// gets or sets Options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}