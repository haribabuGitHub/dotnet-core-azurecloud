// <copyright file="AutoAssignAdjusterCustomizationMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjusterCustomization
{
    using Newtonsoft.Json;

    /// <summary>
    /// The AutoAssignAdjusterCustomizationMapping Class.
    /// </summary>
    public class AutoAssignAdjusterCustomizationMapping
    {
        /// <summary>
		/// Embedded.
		/// </summary>
		[JsonProperty("_embedded")]
        public AutoAssignAdjusterCustomizationList Embedded { get; set; }

        /// <summary>
        /// Links.
        /// </summary>
        [JsonProperty("_links")]
        public Claims.Models.NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
