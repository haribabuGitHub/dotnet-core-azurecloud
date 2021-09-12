// <copyright file="APIResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Application.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// API Response.
    /// </summary>
    /// <typeparam name="T"> Type. </typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public T Embedded { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationItems Links { get; set; }
    }
}
