// <copyright file="SupplementalGrid.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
{
    using Claims.CodesAPI.Models;
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SupplementalGrid.
    /// </summary>
    public class SupplementalGrid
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

        /// <summary>
        /// Gets or sets minimumColumns.
        /// </summary>
        public int minimumColumns { get; set; }
		
		/// <summary>
        /// Gets or sets maximumColumns.
        /// </summary>
        public int maximumColumns { get; set; }
    }

}
