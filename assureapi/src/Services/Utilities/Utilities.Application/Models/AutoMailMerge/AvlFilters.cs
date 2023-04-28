// <copyright file="AvlFilters.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// AvlFilters class.
    /// </summary>
    [XmlRoot(ElementName = "AvlFilters")]
    public class AvlFilters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AvlFilters"/> class.
        /// </summary>
        public AvlFilters()
        {
            Level = new List<Level>();
        }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }
}
