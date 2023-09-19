// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SupplementalList.
    /// </summary>
    [XmlRoot(ElementName = "SupplementalList")]
    public class SupplementalList
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "Paging")]
        public Paging Paging { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<Listrow> Listrow { get; set; }

        /// <summary>
        /// Gets or sets IsSystemTable.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }

        /// <summary>
        /// Gets or sets IsFasEnabled.
        /// </summary>
        [JsonIgnore]
        [XmlElement(ElementName = "IsFasEnabled")]
        public string IsFasEnabled { get; set; }
    }
}
