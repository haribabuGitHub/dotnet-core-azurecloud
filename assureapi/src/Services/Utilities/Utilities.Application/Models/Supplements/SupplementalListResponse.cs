// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Newtonsoft.Json;
    using Utilities.Application.Models;

    /// <summary>
    /// SupplementalListResponse.
    /// </summary>
    public class SupplementalListResponse : ViewModel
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
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>
        /// Gets or sets enable Fas.
        /// </summary>
        public bool EnableFas { get; set; }
    }
}
