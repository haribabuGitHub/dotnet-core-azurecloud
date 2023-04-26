// <copyright file="AutoMailMergeSelFollowupTemplate.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// AutoMailMergeSelFollowupTemplate Class.
    /// </summary>
    [XmlRoot(ElementName = "AutoMailMergeSelFollowupTemplate")]
    public class AutoMailMergeSelFollowupTemplate
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeSelFollowupTemplate"/> class.
        /// </summary>
        public AutoMailMergeSelFollowupTemplate()
        {
            Level = new List<Level>();
            Embedded = new FollowUpGridList();
        }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public FollowUpGridList Embedded { get; set; }
    }
}
