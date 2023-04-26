// <copyright file="AutoMailMergeTemplate.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// AutoMailMergeTemplate Class.
    /// </summary>
    [XmlRoot(ElementName = "AutoMailMergeTemplate")]
    public class AutoMailMergeTemplate
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeTemplate"/> class.
        /// </summary>
        public AutoMailMergeTemplate()
        {
            Level = new List<Level>();
            Selectedname = string.Empty;
            Selectedid = string.Empty;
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
        /// Gets or sets the selectedname.
        /// </summary>
        /// <value>
        /// The selectedname.
        /// </value>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets the selectedid.
        /// </summary>
        /// <value>
        /// The selectedid.
        /// </value>
        [XmlAttribute(AttributeName = "selectedid")]
        public string Selectedid { get; set; }
    }
}
