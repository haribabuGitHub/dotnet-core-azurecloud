// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SupplementalListResponse.
    /// </summary>
    public class SupplementalListResponse
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [JsonProperty("_embedded")]
        public ListSuppRow Listrow { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
