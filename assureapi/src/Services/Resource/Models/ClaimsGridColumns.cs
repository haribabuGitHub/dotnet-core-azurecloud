// <copyright file="ClaimsGridColumns.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Grid Column details.
    /// </summary>
    public class ClaimsGridColumns
    {
        /// <summary>
        /// Gets or sets a value indicating unique column identifier.
        /// </summary>
        [JsonProperty("colId")]
        public string ColId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating column field.
        /// </summary>
        [JsonProperty("field")]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether column filter flag set or not.
        /// </summary>
        [JsonProperty("allowfilter")]
        public bool Allowfilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating column header name.
        /// </summary>
        [JsonProperty("headerName")]
        public string HeaderName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether hide column flag set or not.
        /// </summary>
        [JsonProperty("hide")]
        public bool Hide { get; set; }

        /// <summary>
        /// Gets or sets a value indicating minimum field width.
        /// </summary>
        [JsonProperty("minWidth")]
        public int MinWidth { get; set; }

        /// <summary>
        /// Gets or sets a value indicating field width.
        /// </summary>
        [JsonProperty("width")]
        public int Width { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether selection flag set or not.
        /// </summary>
        [JsonProperty("selected")]
        public bool Selected { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether selection flag set or not.
        /// </summary>
        [JsonProperty("enableHiding")]
        public bool EnableHiding { get; set; }
    }
}
