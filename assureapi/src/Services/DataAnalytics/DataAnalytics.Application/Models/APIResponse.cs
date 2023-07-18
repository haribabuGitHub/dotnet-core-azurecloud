// <copyright file="APIResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Newtonsoft.Json;

namespace DataAnalytics.Application.Models
{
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

    }
}
