// <copyright file="Digital360ErrorMessage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Global360
{
    using Newtonsoft.Json;

    /// <summary>
    /// Digital360ErrorMessage.
    /// </summary>
    public class Digital360ErrorMessage
    {
        /// <summary>
        /// Gets or Sets Error.
        /// </summary>
        [JsonProperty("error")]
        public string Error { get; set; }

        /// <summary>
        /// Gets or Sets Error message.
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
